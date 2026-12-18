namespace OrderApp.Discounts;

/// <summary>The price rules for an order.</summary>
public static class Discount
{
    /// <summary>The part of the price the customer pays: 10% off.</summary>
    public const decimal PayRate = 0.9m;

    public static decimal Apply(decimal amount) => amount * PayRate;
}