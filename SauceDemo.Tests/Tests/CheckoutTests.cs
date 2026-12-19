using SauceDemo.Tests.Data;
using Allure.NUnit;

namespace SauceDemo.Tests.Tests;

[TestFixture]
[AllureNUnit]
[Category("Checkout")]
public class CheckoutTests : AuthenticatedTest
{
    [Test]
    [Category("Smoke")]
    public async Task UserCanCompleteOrder_EndToEnd()
    {
        await Inventory.AddToCartAsync(Products.Backpack);
        await Inventory.AddToCartAsync(Products.BikeLight);

        var cart = await Inventory.Header.OpenCartAsync();
        var info = await cart.CheckoutAsync();
        var overview = await info.ContinueWithAsync(CheckoutInfo.Valid);

        Assert.That(await overview.GetProductNamesAsync(),
            Is.EquivalentTo(new[] { Products.Backpack, Products.BikeLight }));

        var complete = await overview.FinishAsync();
        await Expect(complete.Header).ToHaveTextAsync("Thank you for your order!");
    }

    [Test]
    public async Task Overview_TotalEqualsItemTotalPlusTax()
    {
        await Inventory.AddToCartAsync(Products.Backpack);
        await Inventory.AddToCartAsync(Products.BikeLight);

        var cart = await Inventory.Header.OpenCartAsync();
        var info = await cart.CheckoutAsync();
        var overview = await info.ContinueWithAsync(CheckoutInfo.Valid);

        var itemTotal = await overview.GetItemTotalAsync();
        var tax = await overview.GetTaxAsync();
        var total = await overview.GetTotalAsync();

        Assert.Multiple(() =>
        {
            Assert.That(itemTotal, Is.EqualTo(39.98m), "29.99 + 9.99");
            Assert.That(total, Is.EqualTo(itemTotal + tax));
        });
    }

    [TestCase("", "Kowalski", "00-001", "First Name is required")]
    [TestCase("Jan", "", "00-001", "Last Name is required")]
    [TestCase("Jan", "Kowalski", "", "Postal Code is required")]
    public async Task MissingRequiredField_ShowsValidationError(
        string firstName, string lastName, string postalCode, string expectedError)
    {
        await Inventory.AddToCartAsync(Products.Backpack);
        var cart = await Inventory.Header.OpenCartAsync();
        var info = await cart.CheckoutAsync();

        await info.FillAsync(new CheckoutInfo(firstName, lastName, postalCode));
        await info.ContinueAsync();

        await Expect(info.ErrorMessage).ToContainTextAsync(expectedError);
        await info.ExpectLoadedAsync();
    }
}
