namespace PlaywrightPom.Pages;

public abstract class BasePage
{
    protected readonly IPage Page;

    protected BasePage(IPage page) => Page = page;

    /// <summary>Locator for the site's data-qa attributes.</summary>
    protected ILocator Qa(string value) => Page.Locator($"[data-qa='{value}']");
}
