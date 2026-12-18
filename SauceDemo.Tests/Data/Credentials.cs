namespace SauceDemo.Tests.Data;

public sealed record Credentials(string Username, string Password)
{
    // Publiczne dane z ekranu logowania SauceDemo (to demo, nie sekrety).
    private const string DemoPassword = "secret_sauce";

    public static Credentials Standard => new("standard_user", DemoPassword);
    public static Credentials LockedOut => new("locked_out_user", DemoPassword);
}
