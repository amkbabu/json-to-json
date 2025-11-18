namespace ConfigurationApi.Models.HeadlessApiRequest;

public class HeadlessApiRequestRoot
{
    public Context? Context { get; set; }
    public List<Item>? Items { get; set; }
    public SalesRep? SalesRep { get; set; }
    public BillTo? BillTo { get; set; }
    public ShipTo? ShipTo { get; set; }
    public SoldTo? SoldTo { get; set; }
    public Shipment? Shipment { get; set; }
    public Payment? Payment { get; set; }
    public Metadata? Metadata { get; set; }
}

public class Context
{
    public string? AccountingCompanyCode { get; set; }
    public string? BusinessUnitId { get; set; }
    public string? BusinessUnitCode { get; set; }
    public string? Currency { get; set; }
    public string? Language { get; set; }
    public string? SellingEntity { get; set; }
    public string? StoreId { get; set; }
    public string? SourceAppName { get; set; }
    public string? OriginalSourceAppName { get; set; }
    public string? Region { get; set; }
    public string? Country { get; set; }
    public string? Market { get; set; }
    public string? Segment { get; set; }
}

public class Item
{
    public string? OfferId { get; set; }
    public string? Scope { get; set; }
    public List<ConfiguredSelection>? ConfiguredSelections { get; set; }
    public int Quantity { get; set; }
    public Contract? Contract { get; set; }
}

public class ConfiguredSelection
{
    public string? RequestType { get; set; }
    public string? Id { get; set; }
    public string? Scope { get; set; }
    public List<SelectionGroup>? SelectionGroups { get; set; }
    public List<Alteration>? Alterations { get; set; }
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
    public Dimensions? Dimensions { get; set; }
}

public class Dimensions
{
    public QuantityDimension? Quantity { get; set; }
    public DurationDimension? Duration { get; set; }
}

public class QuantityDimension
{
    public int Value { get; set; }
}

public class DurationDimension
{
    public int Value { get; set; }
    public string? Uom { get; set; }
}

public class Alteration
{
    public string? Action { get; set; }
    public string? Mode { get; set; }
    public string? Type { get; set; }
    public AlterationDetails? Details { get; set; }
}

public class AlterationDetails
{
    public string? Id { get; set; }
    public string? Scope { get; set; }
    public List<Property>? Properties { get; set; }
    public List<SelectionGroup>? SelectionGroups { get; set; }
    public List<string>? Impacts { get; set; }
}

public class Property
{
    public string? Key { get; set; }
    public string? Value { get; set; }
    public string? Category { get; set; }
}

public class Contract
{
    public string? Code { get; set; }
}

public class SalesRep
{
    public string? Type { get; set; }
    public string? SalesRepId { get; set; }
    public Name? Name { get; set; }
    public Contact? Contact { get; set; }
}

public class Name
{
    public string? First { get; set; }
    public string? Middle { get; set; }
    public string? Last { get; set; }
}

public class Contact
{
    public Email? Email { get; set; }
}

public class Email
{
    public string? Address { get; set; }
}

public class BillTo
{
    public Customer? Customer { get; set; }
}

public class ShipTo
{
    public Customer? Customer { get; set; }
}

public class SoldTo
{
    public Customer? Customer { get; set; }
}

public class Customer
{
    public string? Type { get; set; }
    public string? PartyNumber { get; set; }
    public string? DellCustomerNumber { get; set; }
    public string? OriginalDellCustomerNumber { get; set; }
    public string? DellCustomerSiteId { get; set; }
    public string? SalesMotion { get; set; }
    public string? Segment { get; set; }
    public bool IsFunder { get; set; }
    public Address? Address { get; set; }
    public List<CustomerContact>? Contacts { get; set; }
}

public class Address
{
    public string? Id { get; set; }
    public string? Line1 { get; set; }
    public string? City { get; set; }
    public string? CityCode { get; set; }
    public string? State { get; set; }
    public string? Suburb { get; set; }
    public string? District { get; set; }
    public string? Country { get; set; }
    public string? PostalCode { get; set; }
}

public class CustomerContact
{
    public string? RelationShipId { get; set; }
    public string? DellCustomerContactId { get; set; }
    public string? Title { get; set; }
    public Name? Name { get; set; }
    public List<ContactPoint>? ContactPoints { get; set; }
}

public class ContactPoint
{
    public string? Id { get; set; }
    public bool IsPreferred { get; set; }
    public string? EmailAddress { get; set; }
    public string? Purpose { get; set; }
    public string? Type { get; set; }
    public string? FullPhoneNumber { get; set; }
    public PhoneNumber? PhoneNumber { get; set; }
}

public class PhoneNumber
{
    public string? Number { get; set; }
    public string? CountryCode { get; set; }
    public string? AreaCode { get; set; }
    public string? Extension { get; set; }
}

public class Shipment
{
    public List<ShipmentItem>? Items { get; set; }
    public string? ShippingInstructions { get; set; }
    public string? InstallationInstructions { get; set; }
    public Carrier? Carrier { get; set; }
    public string? DeliveryCity { get; set; }
    public string? IncoTerms { get; set; }
    public string? IncoTermsDesc { get; set; }
}

public class ShipmentItem
{
    public string? OfferId { get; set; }
    public ShipmentMethod? Inbound { get; set; }
    public ShipmentMethod? Outbound { get; set; }
}

public class ShipmentMethod
{
    public string? Method { get; set; }
    public string? Description { get; set; }
}

public class Carrier
{
    public string? Name { get; set; }
    public string? AccountNumber { get; set; }
    public string? ServiceLevel { get; set; }
    public string? ServiceLevelDesc { get; set; }
}

public class Payment
{
    public string? PayCode { get; set; }
    public string? Description { get; set; }
    public List<CreditCard>? CreditCard { get; set; }
}

public class CreditCard
{
    public string? CardNumber { get; set; }
    public string? Cid { get; set; }
    public string? CardHolderName { get; set; }
    public string? ExpiryYear { get; set; }
    public string? ExpiryMonth { get; set; }
}

public class Metadata
{
    public CreatedBy? CreatedBy { get; set; }
    public string? ProfileID { get; set; }
}

public class CreatedBy
{
    public Name? Name { get; set; }
    public string? Email { get; set; }
}
