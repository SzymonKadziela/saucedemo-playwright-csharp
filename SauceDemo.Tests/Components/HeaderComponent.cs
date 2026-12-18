using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Components;

/// <summary>Nagłówek widoczny na wszystkich stronach po zalogowaniu.</summary>
public sealed class HeaderComponent(IPage page)
{
    private ILocator CartLink => page.GetByTestId("shopping-cart-link");
    private ILocator MenuButton => page.GetByRole(AriaRole.Button, new() { Name = "Open Menu" });
    private ILocator LogoutLink => page.GetByTestId("logout-sidebar-link");

    public ILocator CartBadge => page.GetByTestId("shopping-cart-badge");

    public async Task<CartPage> OpenCartAsync()
    {
        await CartLink.ClickAsync();
        var cart = new CartPage(page);
        await cart.ExpectLoadedAsync();
        return cart;
    }

    public async Task<LoginPage> LogoutAsync()
    {
        await MenuButton.ClickAsync();
        await LogoutLink.ClickAsync();
        var login = new LoginPage(page);
        await login.ExpectLoadedAsync();
        return login;
    }
}
