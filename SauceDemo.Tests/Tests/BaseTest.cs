using Microsoft.Playwright.NUnit;
using NUnit.Framework.Interfaces;
using SauceDemo.Tests.Config;

namespace SauceDemo.Tests.Tests;

/// <summary>
/// Baza dla wszystkich testów UI: konfiguracja kontekstu przeglądarki
/// oraz trace (screenshoty + snapshoty DOM) zapisywany tylko dla testów, które padły.
/// </summary>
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
        // SauceDemo używa atrybutu data-test zamiast domyślnego data-testid.
        Playwright.Selectors.SetTestIdAttribute("data-test");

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
            tracePath = Path.Combine(TestContext.CurrentContext.WorkDirectory, "traces", $"{safeName}.zip");
        }

        // Path = null => trace jest odrzucany (nie śmiecimy dla zielonych testów).
        await Context.Tracing.StopAsync(new() { Path = tracePath });

        if (tracePath is not null)
        {
            TestContext.AddTestAttachment(tracePath);
        }
    }
}
