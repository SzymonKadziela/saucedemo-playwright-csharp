using Microsoft.Playwright.NUnit;
using NUnit.Framework.Interfaces;
using SauceDemo.Tests.Config;
using Allure.Net.Commons;

namespace SauceDemo.Tests.Tests;

public abstract class BaseTest : PageTest
{
    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = TestConfig.BaseUrl,
        ViewportSize = new ViewportSize { Width = 1366, Height = 768 },
        Locale = "en-US"
    };

    [SetUp]
    public async Task StartTracing()
    {
        Playwright.Selectors.SetTestIdAttribute("data-test");
        AllureApi.AddTestParameter("browser", BrowserName);
        AllureApi.AddParentSuite(BrowserName);
        Context.SetDefaultTimeout(10_000);

        await Context.Tracing.StartAsync(new()
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
    }

    [TearDown]
    public async Task StopTracing()
    {
        var failed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;
        string? tracePath = null;

        if (failed)
        {
            var safeName = Regex.Replace(TestContext.CurrentContext.Test.Name, @"[^\w\-]+", "_");
            var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "traces");
            tracePath = Path.Combine(dir, $"{safeName}.zip");
            await AttachFailureDiagnosticsAsync(dir, safeName);
        }

        await Context.Tracing.StopAsync(new() { Path = tracePath });

        if (tracePath is not null)
        {
            TestContext.AddTestAttachment(tracePath);
            AllureApi.AddAttachment(tracePath, "Playwright trace");
        }
    }

    private async Task AttachFailureDiagnosticsAsync(string dir, string safeName)
    {
        try
        {
            Directory.CreateDirectory(dir);
            var screenshot = Path.Combine(dir, $"{safeName}.png");
            await Page.ScreenshotAsync(new() { Path = screenshot });
            TestContext.AddTestAttachment(screenshot);
            AllureApi.AddAttachment(screenshot, "Screenshot at failure");

            TestContext.Out.WriteLine($"[diagnostics] URL at failure: {Page.Url}");

            var cookies = await Context.CookiesAsync();
            TestContext.Out.WriteLine(
                $"[diagnostics] cookies: {(cookies.Count == 0 ? "(none)" : string.Join(", ", cookies.Select(c => $"{c.Name}={c.Value}")))}");

            var body = await Page.Locator("body").InnerTextAsync(new() { Timeout = 2000 });
            var snippet = body.ReplaceLineEndings(" ");
            TestContext.Out.WriteLine($"[diagnostics] body: {snippet[..Math.Min(snippet.Length, 300)]}");
        }
        catch (Exception ex) when (ex is PlaywrightException or TimeoutException)
        {
            // Strona mogła już zostać zamknięta - diagnostyka jest best-effort.
        }
    }
}