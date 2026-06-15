using OrderFlow.Domain.Common;

namespace OrderFlow.Domain.ValueObjects;

public sealed class ShippingAddress : IEquatable<ShippingAddress>
{
    public string FullName { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public string AddressLine { get; private set; } = string.Empty;
    public string Ward { get; private set; } = string.Empty;
    public string District { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string Country { get; private set; } = "Vietnam";

    private ShippingAddress()
    {
    }

    public ShippingAddress(
        string fullName,
        string phoneNumber,
        string addressLine,
        string ward,
        string district,
        string city,
        string country = "Vietnam")
    {
        FullName = Guard.RequiredString(fullName, nameof(fullName), 150);
        PhoneNumber = Guard.RequiredString(phoneNumber, nameof(phoneNumber), 30);
        AddressLine = Guard.RequiredString(addressLine, nameof(addressLine), 250);
        Ward = Guard.RequiredString(ward, nameof(ward), 100);
        District = Guard.RequiredString(district, nameof(district), 100);
        City = Guard.RequiredString(city, nameof(city), 100);
        Country = Guard.RequiredString(country, nameof(country), 100);
    }

    public bool Equals(ShippingAddress? other)
    {
        return other is not null
            && FullName == other.FullName
            && PhoneNumber == other.PhoneNumber
            && AddressLine == other.AddressLine
            && Ward == other.Ward
            && District == other.District
            && City == other.City
            && Country == other.Country;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as ShippingAddress);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(FullName, PhoneNumber, AddressLine, Ward, District, City, Country);
    }
}
