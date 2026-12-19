using SauceDemo.Tests.Data;
using Allure.NUnit;

namespace SauceDemo.Tests.Tests;

[TestFixture]
[AllureNUnit]
[Category("Inventory")]
public class InventoryTests : AuthenticatedTest
{
    [Test]
    public async Task Inventory_ShowsSixProducts()
    {
        await Expect(Inventory.Items).ToHaveCountAsync(6);
    }

    [Test]
    public async Task SortByNameAscending_OrdersProductsAlphabetically()
    {
        await Inventory.SortByAsync(SortOption.NameAscending);

        Assert.That(await Inventory.GetProductNamesAsync(), Is.Ordered.Using<string>(StringComparer.Ordinal));
    }

    [Test]
    public async Task SortByNameDescending_OrdersProductsReverseAlphabetically()
    {
        await Inventory.SortByAsync(SortOption.NameDescending);

        Assert.That(await Inventory.GetProductNamesAsync(), Is.Ordered.Descending.Using<string>(StringComparer.Ordinal));
    }

    [Test]
    public async Task SortByPriceLowToHigh_OrdersProductsByPriceAscending()
    {
        await Inventory.SortByAsync(SortOption.PriceLowToHigh);

        Assert.That(await Inventory.GetProductPricesAsync(), Is.Ordered);
    }

    [Test]
    public async Task SortByPriceHighToLow_OrdersProductsByPriceDescending()
    {
        await Inventory.SortByAsync(SortOption.PriceHighToLow);

        Assert.That(await Inventory.GetProductPricesAsync(), Is.Ordered.Descending);
    }

    [Test]
    public async Task AddingProducts_UpdatesCartBadge()
    {
        await Inventory.AddToCartAsync(Products.Backpack);
        await Expect(Inventory.Header.CartBadge).ToHaveTextAsync("1");

        await Inventory.AddToCartAsync(Products.BikeLight);
        await Expect(Inventory.Header.CartBadge).ToHaveTextAsync("2");
    }

    [Test]
    public async Task RemovingLastProduct_HidesCartBadge()
    {
        await Inventory.AddToCartAsync(Products.Backpack);
        await Inventory.RemoveFromCartAsync(Products.Backpack);

        await Expect(Inventory.Header.CartBadge).ToBeHiddenAsync();
    }

    [Test]
    public async Task Logout_ReturnsToLoginPage()
    {
        var login = await Inventory.Header.LogoutAsync();

        await login.ExpectLoadedAsync();
    }
}
