using SauceDemo.Tests.Data;

namespace SauceDemo.Tests.Pages;

public sealed class LoginPage(IPage page) : BasePage(page)
{
    protected override string Path => "/";

    protected override ILocator ReadyIndicator => LoginButton;

    private ILocator UsernameInput => Page.GetByTestId("username");
    private ILocator PasswordInput => Page.GetByTestId("password");
    private ILocator LoginButton => Page.GetByTestId("login-button");

    public ILocator ErrorMessage => Page.GetByTestId("error");

    /// <summary>Wysyła formularz bez zakładania, że logowanie się uda (do testów negatywnych).</summary>
    public async Task SubmitAsync(string username, string password)
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    /// <summary>Happy path: loguje i zwraca stronę, na której użytkownik ma wylądować.</summary>
    public async Task<InventoryPage> LoginAsync(Credentials credentials)
    {
        await SubmitAsync(credentials.Username, credentials.Password);
        var inventory = new InventoryPage(Page);
        await inventory.ExpectLoadedAsync();
        return inventory;
    }
}
