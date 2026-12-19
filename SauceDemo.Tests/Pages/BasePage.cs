namespace SauceDemo.Tests.Pages;

public abstract class BasePage(IPage page)
{
    protected IPage Page { get; } = page;

    /// <summary>Ścieżka względna do BaseURL.</summary>
    protected abstract string Path { get; }

    /// <summary>Element, którego widoczność dowodzi, że strona jest naprawdę wyrenderowana.</summary>
    protected abstract ILocator ReadyIndicator { get; }

    public async Task OpenAsync() => await Page.GotoAsync(Path);

    public async Task ExpectLoadedAsync()
    {
        await Assertions.Expect(Page).ToHaveURLAsync(new Regex($"{Regex.Escape(Path)}$"));
        await Assertions.Expect(ReadyIndicator).ToBeVisibleAsync();
    }
}