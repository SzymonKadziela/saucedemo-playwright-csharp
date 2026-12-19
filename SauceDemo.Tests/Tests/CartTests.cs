using SauceDemo.Tests.Data;
using Allure.NUnit;

namespace SauceDemo.Tests.Tests;

[TestFixture]
[AllureNUnit]
[Category("Cart")]
public class CartTests : AuthenticatedTest
{
    [Test]
    public async Task Cart_ContainsExactlyTheAddedProducts()
    {
        await Inventory.AddToCartAsync(Products.Backpack);
        await Inventory.AddToCartAsync(Products.BoltTShirt);

        var cart = await Inventory.Header.OpenCartAsync();

        Assert.That(await cart.GetProductNamesAsync(),
            Is.EquivalentTo(new[] { Products.Backpack, Products.BoltTShirt }));
    }

    [Test]
    public async Task RemovingProductInCart_LeavesRemainingItems()
    {
        await Inventory.AddToCartAsync(Products.Backpack);
        await Inventory.AddToCartAsync(Products.BikeLight);
        var cart = await Inventory.Header.OpenCartAsync();

        await cart.RemoveAsync(Products.Backpack);

        await Expect(cart.Items).ToHaveCountAsync(1);
        Assert.That(await cart.GetProductNamesAsync(), Is.EqualTo(new[] { Products.BikeLight }));
    }
}
