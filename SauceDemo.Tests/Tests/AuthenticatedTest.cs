using SauceDemo.Tests.Data;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

/// <summary>Baza dla testów, które zaczynają od zalogowanego użytkownika (logowanie przez UI testowane osobno).</summary>
public abstract class AuthenticatedTest : BaseTest
{
    protected InventoryPage Inventory { get; private set; } = null!;

    [SetUp]
    public async Task LoginAsStandardUser()
    {
        var login = new LoginPage(Page);
        await login.OpenAsync();
        Inventory = await login.LoginAsync(Credentials.Standard);
    }
}
