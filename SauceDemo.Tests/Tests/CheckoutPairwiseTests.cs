using SauceDemo.Tests.Data;
using Allure.NUnit;

namespace SauceDemo.Tests.Tests;

[TestFixture]
[AllureNUnit]
[Category("Pairwise")]
public class CheckoutPairwiseTests : AuthenticatedTest
{
    // Czynnik 1: sortowanie
    private static readonly SortOption[] Sorts =
    [
        SortOption.NameAscending,
        SortOption.PriceLowToHigh,
        SortOption.PriceHighToLow
    ];

    // Czynnik 2: zawartość koszyka
    private static readonly string[][] Baskets =
    [
        [Products.Backpack],
        [Products.BikeLight, Products.BoltTShirt],
        [Products.Backpack, Products.BikeLight, Products.BoltTShirt]
    ];

    // Czynnik 3: dane klienta
    private static readonly CheckoutInfo[] Customers =
    [
        CheckoutInfo.Valid,
        new("Zażółć", "Gęślą-Jaźń", "00-001"),
        new(new string('A', 100), new string('B', 100), "99999999")
    ];

    // L9 (trzy pierwsze kolumny): 9 przypadków zamiast 3 x 3 x 3 = 27.
    // Każda para poziomów z dowolnych dwóch czynników występuje dokładnie raz.
    private static readonly int[][] L9 =
    [
        [0, 0, 0], [0, 1, 1], [0, 2, 2],
        [1, 0, 1], [1, 1, 2], [1, 2, 0],
        [2, 0, 2], [2, 1, 0], [2, 2, 1]
    ];

    public static IEnumerable<TestCaseData> Cases() =>
        L9.Select(row => new TestCaseData(Sorts[row[0]], Baskets[row[1]], Customers[row[2]])
            .SetName($"Order_{Sorts[row[0]]}_Basket{row[1]}_Customer{row[2]}"));

    [TestCaseSource(nameof(Cases))]
    public async Task UserCanCompleteOrder(SortOption sort, string[] basket, CheckoutInfo customer)
    {
        await Inventory.SortByAsync(sort);
        foreach (var product in basket)
        {
            await Inventory.AddToCartAsync(product);
        }

        var cart = await Inventory.Header.OpenCartAsync();
        var info = await cart.CheckoutAsync();
        var overview = await info.ContinueWithAsync(customer);

        Assert.That(await overview.GetProductNamesAsync(), Is.EquivalentTo(basket));
        Assert.That(await overview.GetItemTotalAsync(), Is.EqualTo(basket.Sum(Products.PriceOf)));

        var complete = await overview.FinishAsync();
        await Expect(complete.Header).ToHaveTextAsync("Thank you for your order!");
    }
}