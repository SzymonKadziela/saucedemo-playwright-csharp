using SauceDemo.Tests.Data;

namespace SauceDemo.Tests.Pages;

public sealed class CheckoutInformationPage(IPage page) : BasePage(page)
{
    protected override string Path => "/checkout-step-one.html";

    protected override ILocator ReadyIndicator => Page.GetByTestId("title");

    public ILocator ErrorMessage => Page.GetByTestId("error");

    public async Task FillAsync(CheckoutInfo info)
    {
        await Page.GetByTestId("firstName").FillAsync(info.FirstName);
        await Page.GetByTestId("lastName").FillAsync(info.LastName);
        await Page.GetByTestId("postalCode").FillAsync(info.PostalCode);
    }

    /// <summary>Klika Continue bez zakładania sukcesu (testy walidacji).</summary>
    public async Task ContinueAsync() => await Page.GetByTestId("continue").ClickAsync();

    public async Task<CheckoutOverviewPage> ContinueWithAsync(CheckoutInfo info)
    {
        await FillAsync(info);
        await ContinueAsync();
        var overview = new CheckoutOverviewPage(Page);
        await overview.ExpectLoadedAsync();
        return overview;
    }
}
