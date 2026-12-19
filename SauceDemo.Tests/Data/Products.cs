namespace SauceDemo.Tests.Data;

public static class Products
{
    public const string Backpack = "Sauce Labs Backpack";
    public const string BikeLight = "Sauce Labs Bike Light";
    public const string BoltTShirt = "Sauce Labs Bolt T-Shirt";

    public static decimal PriceOf(string name) => name switch
    {
        Backpack => 29.99m,
        BikeLight => 9.99m,
        BoltTShirt => 15.99m,
        _ => throw new ArgumentException($"Unknown product: {name}")
    };
}


