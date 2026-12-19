using SauceDemo.Tests.Data;
using SauceDemo.Tests.Pages;
using Allure.NUnit;

namespace SauceDemo.Tests.Tests;

[TestFixture]
[AllureNUnit]
[Category("Login")]
public class LoginTests : BaseTest
{
    private LoginPage _loginPage = null!;

    [SetUp]
    public async Task OpenLoginPage()
    {
        _loginPage = new LoginPage(Page);
        await _loginPage.OpenAsync();
    }

    [Test]
    public async Task ValidUser_CanLogin()
    {
        var inventory = await _loginPage.LoginAsync(Credentials.Standard);

        await Expect(inventory.Title).ToHaveTextAsync("Products");
    }

    [TestCase("locked_out_user", "secret_sauce", "Sorry, this user has been locked out.")]
    [TestCase("standard_user", "wrong_password", "Username and password do not match any user in this service")]
    [TestCase("", "secret_sauce", "Username is required")]
    [TestCase("standard_user", "", "Password is required")]
    public async Task InvalidCredentials_ShowError(string username, string password, string expectedError)
    {
        await _loginPage.SubmitAsync(username, password);

        await Expect(_loginPage.ErrorMessage).ToContainTextAsync(expectedError);
        await _loginPage.ExpectLoadedAsync();
    }

    [Test]
    public async Task AnonymousUser_CannotOpenInventoryDirectly()
    {
        await new InventoryPage(Page).OpenAsync();

        await Expect(_loginPage.ErrorMessage)
            .ToContainTextAsync("You can only access '/inventory.html' when you are logged in.");
    }
}
