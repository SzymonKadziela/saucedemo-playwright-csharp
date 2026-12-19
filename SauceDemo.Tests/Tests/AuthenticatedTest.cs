using SauceDemo.Tests.Config;
using SauceDemo.Tests.Data;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

/// <summary>
/// Baza dla testów zaczynających od zalogowanego użytkownika.
/// Sesję ustawiamy ciasteczkiem (szybciej i stabilniej); logowanie przez UI pokrywa LoginTests.
/// </summary>
public abstract class AuthenticatedTest : BaseTest
{
    protected InventoryPage Inventory { get; private set; } = null!;

    [SetUp]
    public async Task LoginAsStandardUser()
    {
        await Context.AddCookiesAsync(
        [
            new Cookie
            {
                Name = "session-username",
                Value = Credentials.Standard.Username,
                Url = TestConfig.BaseUrl
            }
        ]);

        Inventory = new InventoryPage(Page);
        await Inventory.OpenAsync();
        await Inventory.ExpectLoadedAsync();
    }
}