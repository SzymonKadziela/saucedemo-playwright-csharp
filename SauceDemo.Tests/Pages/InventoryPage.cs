using System.Globalization;
using SauceDemo.Tests.Components;
using SauceDemo.Tests.Data;

namespace SauceDemo.Tests.Pages;

public sealed class InventoryPage(IPage page) : BasePage(page)
{
    protected override string Path => "/inventory.html";

    protected override ILocator ReadyIndicator => Page.GetByTestId("title");

    public HeaderComponent Header { get; } = new(page);

    public ILocator Title => Page.GetByTestId("title");
    public ILocator Items => Page.GetByTestId("inventory-item");

    private ILocator SortDropdown => Page.GetByTestId("product-sort-container");
    private ILocator ItemByName(string name) => Items.Filter(new() { HasText = name });

    public async Task AddToCartAsync(string productName) =>
        await ItemByName(productName).GetByRole(AriaRole.Button, new() { Name = "Add to cart" }).ClickAsync();

    public async Task RemoveFromCartAsync(string productName) =>
        await ItemByName(productName).GetByRole(AriaRole.Button, new() { Name = "Remove" }).ClickAsync();

    public async Task SortByAsync(SortOption option) =>
        await SortDropdown.SelectOptionAsync(option.ToOptionValue());

    public async Task<IReadOnlyList<string>> GetProductNamesAsync() =>
        await Page.GetByTestId("inventory-item-name").AllTextContentsAsync();

    public async Task<IReadOnlyList<decimal>> GetProductPricesAsync()
    {
        var raw = await Page.GetByTestId("inventory-item-price").AllTextContentsAsync();
        return raw.Select(p => decimal.Parse(p.TrimStart('$'), CultureInfo.InvariantCulture)).ToList();
    }
}
