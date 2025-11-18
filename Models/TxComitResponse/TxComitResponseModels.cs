namespace ConfigurationApi.Models.TxComitResponse;

public class TxComitResponseRoot
{
    public SnapshotRequest? SnapshotRequest { get; set; }
    public ConfiguredItem? ConfiguredItem { get; set; }
}

public class SnapshotRequest
{
    public CommerceContext? CommerceContext { get; set; }
    public ConfiguredSelections? ConfiguredSelections { get; set; }
}

public class CommerceContext
{
    public string? Market { get; set; }
    public string? Segment { get; set; }
    public string? Store { get; set; }
    public string? StoreId { get; set; }
    public string? Region { get; set; }
    public string? Language { get; set; }
    public string? Currency { get; set; }
    public string? SourceApplicationName { get; set; }
    public string? CustomerSet { get; set; }
    public string? Country { get; set; }
}

public class ConfiguredSelections
{
    public string? RequestType { get; set; }
    public Customization? Customization { get; set; }
    public string? Id { get; set; }
    public string? InstanceId { get; set; }
    public string? Scope { get; set; }
    public List<SelectionGroup>? SelectionGroups { get; set; }
    public List<Alteration>? Alterations { get; set; }
}

public class Customization
{
    public bool IncludeUnselectedRecommendations { get; set; }
}

public class SelectionGroup
{
    public string? Id { get; set; }
    public List<Selection>? Selections { get; set; }
}

public class Selection
{
    public string? Id { get; set; }
    public bool Selected { get; set; }
    public Dictionary<string, object>? VariableSelections { get; set; }
    public Dictionary<string, object>? RequestContext { get; set; }
}

public class Alteration
{
    // Add alteration properties if needed
}

public class ConfiguredItem
{
    public Authoring? Authoring { get; set; }
    public string? Id { get; set; }
    public string? Name { get; set; }
    public ItemType? ItemType { get; set; }
    public Aliases? Aliases { get; set; }
    public List<ItemSelectionGroup>? SelectionGroups { get; set; }
    public List<ComponentSelection>? ComponentSelections { get; set; }
    public string? InstanceId { get; set; }
    public List<Property>? Properties { get; set; }
    public string? AuthoringSource { get; set; }
    public string? Status { get; set; }
    public string? Edition { get; set; }
    public string? GoLiveDate { get; set; }
    public ProductTaxonomy? ProductTaxonomy { get; set; }
}

public class Authoring
{
    public string? AuthoringSource { get; set; }
    public string? CreatedDate { get; set; }
    public string? CreatedBy { get; set; }
}

public class ItemType
{
    public bool Configurable { get; set; }
    public string? Scope { get; set; }
    public bool FixedHardware { get; set; }
    public bool StandardConfig { get; set; }
    public Classifications? Classifications { get; set; }
}

public class Classifications
{
    public string? ProductClassification { get; set; }
    public string? ItemClass { get; set; }
    public string? ModelType { get; set; }
    public string? TaaCompliant { get; set; }
    public string? GsaCompliant { get; set; }
    public string? GlobalPortalVariance { get; set; }
    public string? ItemClassSelection { get; set; }
}

public class Aliases
{
    public string? Model { get; set; }
    public string? Primary { get; set; }
    public string? Name { get; set; }
}

public class ItemSelectionGroup
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? Type { get; set; }
    public Aliases? Aliases { get; set; }
    public Classifications? Classifications { get; set; }
    public Links? Links { get; set; }
    public int Sequence { get; set; }
}

public class Links
{
    public Link? Part { get; set; }
}

public class Link
{
    public string? RelativeHref { get; set; }
}

public class ComponentSelection
{
    public string? Id { get; set; }
    public bool Tied { get; set; }
    public string? Type { get; set; }
    public Aliases? Aliases { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool Required { get; set; }
    public bool MultiSelect { get; set; }
    public bool MultiQuantity { get; set; }
    public int Sequence { get; set; }
    public string? Seq { get; set; }
    public string? VisibilityFilter { get; set; }
    public Classifications? Classifications { get; set; }
    public List<Component>? Components { get; set; }
    public List<ItemSelectionGroup>? SelectionGroups { get; set; }
}

public class Component
{
    public int Sequence { get; set; }
    public string? Seq { get; set; }
    public bool Selected { get; set; }
    public string? VisibilityFilter { get; set; }
    public int ComponentIdentifier { get; set; }
    public ComponentDetail? Component { get; set; }
}

public class ComponentDetail
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Type { get; set; }
    public Aliases? Aliases { get; set; }
    public Classifications? Classifications { get; set; }
    public List<Property>? Properties { get; set; }
    public Dimensions? Dimensions { get; set; }
}

public class Property
{
    public string? Key { get; set; }
    public string? Value { get; set; }
    public string? Category { get; set; }
}

public class Dimensions
{
    public Quantity? Quantity { get; set; }
    public Duration? Duration { get; set; }
}

public class Quantity
{
    public int Value { get; set; }
}

public class Duration
{
    public int Value { get; set; }
    public string? Uom { get; set; }
}

public class ProductTaxonomy
{
    public string? ProductBrandId { get; set; }
    public string? SubBrandId { get; set; }
    public string? Category { get; set; }
    public string? CategoryCode { get; set; }
    public string? ProductLine { get; set; }
    public string? ProductLineCode { get; set; }
    public string? Platform { get; set; }
    public string? PlatformCode { get; set; }
}
