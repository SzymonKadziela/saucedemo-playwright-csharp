namespace SauceDemo.Tests.Data;

public sealed record CheckoutInfo(string FirstName, string LastName, string PostalCode)
{
    public static CheckoutInfo Valid => new("Jan", "Kowalski", "00-001");
}
