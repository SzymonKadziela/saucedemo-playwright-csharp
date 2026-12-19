namespace SauceDemo.Tests.Pages;

public sealed class CheckoutCompletePage(IPage page) : BasePage(page)
{
    protected override string Path => "/checkout-complete.html";

    protected override ILocator ReadyIndicator => Page.GetByTestId("title");

    public ILocator Header => Page.GetByTestId("complete-header");
}
