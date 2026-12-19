using Microsoft.Playwright.NUnit;
using NUnit.Framework.Interfaces;
using SauceDemo.Tests.Config;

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
            TestContext.Out.WriteLine($"[diagnostics] URL at failure: {Page.Url}");
        }
        catch (PlaywrightException)
        {
            // Strona mogła już zostać zamknięta - diagnostyka jest best-effort.
        }
    }
}