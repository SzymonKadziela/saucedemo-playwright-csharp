namespace SauceDemo.Tests.Config;

public static class TestConfig
{
    /// <summary>Nadpisywalne zmienną środowiskową BASE_URL (np. w CI lub pod inne środowisko).</summary>
    public static string BaseUrl =>
        Environment.GetEnvironmentVariable("BASE_URL") ?? "https://www.saucedemo.com";
}
