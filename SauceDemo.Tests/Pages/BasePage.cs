namespace SauceDemo.Tests.Pages;

public abstract class BasePage(IPage page)
{
    protected IPage Page { get; } = page;

    /// <summary>Ścieżka względna do BaseURL.</summary>
    protected abstract string Path { get; }

    public async Task OpenAsync() => await Page.GotoAsync(Path);

    /// <summary>Guard: potwierdza, że przeglądarka faktycznie jest na tej stronie.</summary>
    public async Task ExpectLoadedAsync() =>
        await Assertions.Expect(Page).ToHaveURLAsync(new Regex($"{Regex.Escape(Path)}$"));
}
