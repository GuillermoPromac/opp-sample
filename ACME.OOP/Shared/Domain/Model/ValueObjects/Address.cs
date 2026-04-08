namespace ACME.OOP.Shared.Domain.Model.ValueObjects;

/// <summary>
/// Represents an international physical address value object.
/// </summary>
public record Address
{
    public string Street { get; init; }
    public string Number { get; init; }
    public string City { get; init; }
    public string? StateOrRegion { get; init; }
    public string PostalCode { get; init; }
    public string Country { get; init; }
    
    /// <summary>
    /// Creates a new instance of the <see cref="Address"/> value objects.
    /// </summary>
    /// <param name="street">the street name, which must not be null or blank</param>
    /// <param name="number">the street number, which must not be null or blank</param>
    /// <param name="city">the city name, which must not be null or blank</param>
    /// <param name="stateOrRegion">the state or region, which can be null or blank</param>
    /// <param name="postalCode">the postal code, which must not be null or blank</param>
    /// <param name="country">the country name, which must not be null or blank</param>
    /// <exception cref="ArgumentException">thrown when any of the required parameters are null or blank</exception>
    public Address (string street, string number, string city, string? stateOrRegion, string postalCode, string country)
    {
        if (string.IsNullOrWhiteSpace(street) )
            throw new ArgumentException("Street cannot be null or whitespace.", nameof(street));
        if (string.IsNullOrWhiteSpace(number))
            throw new ArgumentException("Number cannot be null or whitespace.", nameof(number));
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be null or whitespace.", nameof(city));
        if (string.IsNullOrWhiteSpace(postalCode))
            throw new ArgumentException("Postal code cannot be null or whitespace.", nameof(postalCode));
        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Country cannot be null or whitespace.", nameof(country));
        Street = street;
        Number = number;
        City = city;
        StateOrRegion = stateOrRegion;
        PostalCode = postalCode;
        Country = country;
    }
    
    /// <summary>
    /// Returns a string representation of the address in a standard format.
    /// </summary>
    /// <returns>A string in the format "Street Number, City, StateOrRegion, PostalCode, Country". The StateOrRegion part is included only if it is not null or blank.</returns>
    public override string ToString() => $"{Street} {Number}, {City}, {(string.IsNullOrWhiteSpace(StateOrRegion) ? "" : StateOrRegion + ", ")}{PostalCode}, {Country}";

}