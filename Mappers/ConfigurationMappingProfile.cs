using AutoMapper;
using ConfigurationApi.Models.Request1;
using ConfigurationApi.Models.Request2;

namespace ConfigurationApi.Mappers;

public class ConfigurationMappingProfile : Profile
{
    public ConfigurationMappingProfile()
    {
        // Main mapping from Request2Root to Request1Root
        CreateMap<Request2Root, Request1Root>()
            .ForMember(dest => dest.Context, opt => opt.MapFrom(src => src.SnapshotRequest!.CommerceContext))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => MapItems(src)))
            .ForMember(dest => dest.SalesRep, opt => opt.Ignore())
            .ForMember(dest => dest.BillTo, opt => opt.Ignore())
            .ForMember(dest => dest.ShipTo, opt => opt.Ignore())
            .ForMember(dest => dest.SoldTo, opt => opt.Ignore())
            .ForMember(dest => dest.Shipment, opt => opt.Ignore())
            .ForMember(dest => dest.Payment, opt => opt.Ignore())
            .ForMember(dest => dest.Metadata, opt => opt.MapFrom(src => MapMetadata(src)));

        // Map CommerceContext to Context
        CreateMap<CommerceContext, Context>()
            .ForMember(dest => dest.AccountingCompanyCode, opt => opt.Ignore())
            .ForMember(dest => dest.BusinessUnitId, opt => opt.Ignore())
            .ForMember(dest => dest.BusinessUnitCode, opt => opt.Ignore())
            .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.Currency))
            .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language))
            .ForMember(dest => dest.SellingEntity, opt => opt.Ignore())
            .ForMember(dest => dest.StoreId, opt => opt.MapFrom(src => src.StoreId))
            .ForMember(dest => dest.SourceAppName, opt => opt.MapFrom(src => src.SourceApplicationName))
            .ForMember(dest => dest.OriginalSourceAppName, opt => opt.MapFrom(src => src.SourceApplicationName))
            .ForMember(dest => dest.Region, opt => opt.MapFrom(src => src.Region))
            .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Country))
            .ForMember(dest => dest.Market, opt => opt.MapFrom(src => src.Market))
            .ForMember(dest => dest.Segment, opt => opt.MapFrom(src => src.Segment));

        // Map ConfiguredSelections to Request1 ConfiguredSelection
        CreateMap<Request2.ConfiguredSelections, Request1.ConfiguredSelection>()
            .ForMember(dest => dest.RequestType, opt => opt.MapFrom(src => src.RequestType))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Scope, opt => opt.MapFrom(src => src.Scope))
            .ForMember(dest => dest.SelectionGroups, opt => opt.MapFrom(src => src.SelectionGroups))
            .ForMember(dest => dest.Alterations, opt => opt.MapFrom(src => src.Alterations));

        // Map SelectionGroup from Request2 to Request1
        CreateMap<Request2.SelectionGroup, Request1.SelectionGroup>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Selections, opt => opt.MapFrom(src => src.Selections));

        // Map Selection from Request2 to Request1
        CreateMap<Request2.Selection, Request1.Selection>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Selected, opt => opt.MapFrom(src => src.Selected))
            .ForMember(dest => dest.Dimensions, opt => opt.Ignore());
    }

    private List<Item> MapItems(Request2Root src)
    {
        var items = new List<Item>();

        if (src.SnapshotRequest?.ConfiguredSelections != null && src.ConfiguredItem != null)
        {
            var item = new Item
            {
                OfferId = src.ConfiguredItem.Id,
                Scope = src.SnapshotRequest.ConfiguredSelections.Scope,
                Quantity = 1, // Default quantity, can be extracted from properties if available
                ConfiguredSelections = new List<Request1.ConfiguredSelection>()
            };

            var configuredSelection = new Request1.ConfiguredSelection
            {
                RequestType = src.SnapshotRequest.ConfiguredSelections.RequestType,
                Id = src.SnapshotRequest.ConfiguredSelections.Id,
                Scope = src.SnapshotRequest.ConfiguredSelections.Scope,
                SelectionGroups = src.SnapshotRequest.ConfiguredSelections.SelectionGroups?
                    .Select(sg => new Request1.SelectionGroup
                    {
                        Id = sg.Id,
                        Selections = sg.Selections?
                            .Where(s => s.Selected)
                            .Select(s => new Request1.Selection
                            {
                                Id = s.Id,
                                Selected = s.Selected,
                                Dimensions = new Request1.Dimensions
                                {
                                    Quantity = new Request1.QuantityDimension { Value = 1 }
                                }
                            }).ToList()
                    }).ToList(),
                Alterations = new List<Request1.Alteration>()
            };

            item.ConfiguredSelections.Add(configuredSelection);
            items.Add(item);
        }

        return items;
    }

    private Request1.Metadata? MapMetadata(Request2Root src)
    {
        if (src.ConfiguredItem?.Authoring == null)
            return null;

        return new Request1.Metadata
        {
            CreatedBy = new Request1.CreatedBy
            {
                Name = new Request1.Name
                {
                    First = src.ConfiguredItem.Authoring.CreatedBy,
                    Middle = null,
                    Last = null
                },
                Email = null
            },
            ProfileID = null
        };
    }
}
