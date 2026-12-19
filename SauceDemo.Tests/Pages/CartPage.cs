namespace SauceDemo.Tests.Pages;

public sealed class CartPage(IPage page) : BasePage(page)
{
    protected override string Path => "/cart.html";

    protected override ILocator ReadyIndicator => Page.GetByTestId("title");

    public ILocator Items => Page.GetByTestId("inventory-item");

    public async Task<IReadOnlyList<string>> GetProductNamesAsync() =>
        await Page.GetByTestId("inventory-item-name").AllTextContentsAsync();

    public async Task RemoveAsync(string productName) =>
        await Items.Filter(new() { HasText = productName })
            .GetByRole(AriaRole.Button, new() { Name = "Remove" }).ClickAsync();

    public async Task<CheckoutInformationPage> CheckoutAsync()
    {
        await Page.GetByTestId("checkout").ClickAsync();
        var next = new CheckoutInformationPage(Page);
        await next.ExpectLoadedAsync();
        return next;
    }
}
