namespace SauceDemo.Tests.Pages;

public sealed class InventoryPage(IPage page) : BasePage(page)
{
    protected override string Path => "/inventory.html";

    public ILocator Title => Page.GetByTestId("title");
}
