namespace SauceDemo.Tests.Pages;

public sealed class CheckoutCompletePage(IPage page) : BasePage(page)
{
    protected override string Path => "/checkout-complete.html";

    public ILocator Header => Page.GetByTestId("complete-header");
}
