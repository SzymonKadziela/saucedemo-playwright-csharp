using System.Globalization;

namespace SauceDemo.Tests.Pages;

public sealed class CheckoutOverviewPage(IPage page) : BasePage(page)
{
    protected override string Path => "/checkout-step-two.html";

    protected override ILocator ReadyIndicator => Page.GetByTestId("title");

    public async Task<IReadOnlyList<string>> GetProductNamesAsync() =>
        await Page.GetByTestId("inventory-item-name").AllTextContentsAsync();

    public async Task<decimal> GetItemTotalAsync() => await ReadAmountAsync("subtotal-label");
    public async Task<decimal> GetTaxAsync() => await ReadAmountAsync("tax-label");
    public async Task<decimal> GetTotalAsync() => await ReadAmountAsync("total-label");

    public async Task<CheckoutCompletePage> FinishAsync()
    {
        await Page.GetByTestId("finish").ClickAsync();
        var complete = new CheckoutCompletePage(Page);
        await complete.ExpectLoadedAsync();
        return complete;
    }

    // Etykiety mają postać "Item total: $39.98" - wyciągamy samą kwotę.
    private async Task<decimal> ReadAmountAsync(string testId)
    {
        var text = await Page.GetByTestId(testId).TextContentAsync() ?? string.Empty;
        var match = Regex.Match(text, @"\$(\d+(?:\.\d+)?)");
        return match.Success
            ? decimal.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture)
            : throw new InvalidOperationException($"Cannot parse amount from '{text}'.");
    }
}
