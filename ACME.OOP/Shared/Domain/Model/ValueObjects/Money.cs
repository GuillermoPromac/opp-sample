namespace ACME.OOP.Shared.Domain.Model.ValueObjects;

/// <summary>
/// Represents a monetary value object.
/// </summary>
public record Money
{
    public decimal Amount { get; init; }
    public string Currrency { get; init; }

    /// <summary>
    /// Creates a new instance of the <see cref="Money"/> value object.
    /// </summary>
    /// <param name="amount">The monetary amount. Must be greater than zero.</param>
    /// <param name="currency">The currency code (ISO 4217). Must be a valid 3-letter code.</param>
    /// <exception cref="ArgumentException">Thrown when the amount is not greater than zero or the currency code is invalid.</exception>
    public Money(decimal amount, string currency)
    {
        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
            throw new ArgumentException("Currency must be a valid ISO 4217 currency code.", nameof(currency));
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.", nameof(amount));
        Amount = amount;
        Currrency = currency;
    }
    
    /// <summary>
    ///  Return a string representation of the money value.
    /// </summary>
    /// <returns>A string in the format "Amount Currency".</returns>
    public override string ToString() => $"{Amount} {Currrency}";

    /// <summary>
    /// Represents zero money.
    /// </summary>
    public static Money Zero => new(0, "USD");
    
    /// <summary>
    /// Adds two money values together.
    /// </summary>
    /// <param name="other">The other <see cref="Money"/> value to add. Can be null, in which case the original money value is returned.</param>
    /// <returns>A new <see cref="Money"/> instance representing the sum of the two money values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the currencies of the two money values do not match.</exception>
    public Money Add(Money? other)
    {
        if (other == null) return this;
        
        if (Currrency != other.Currrency)
            throw new InvalidOperationException("Cannot add money with different currencies.");
        return new Money(Amount + other.Amount, Currrency);
    }
    
    /// <summary>
    /// Multiplies the money value by a given factor.
    /// </summary>
    /// <param name="factor">The factor to multiply the money value by. Must be greater than zero.</param>
    /// <returns>A new <see cref="Money"/> instance representing the result of the multiplication.</returns>
    public Money Multiply(int factor) => new Money(Amount * factor, Currrency);
}