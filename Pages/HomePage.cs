using Allure.NUnit.Attributes;

namespace PlaywrightPom.Pages;

public class HomePage : BasePage
{
    public HomePage(IPage page) : base(page) { }

    public ILocator LoggedInLabel => Page.Locator("a:has-text('Logged in as')");
    public ILocator LoginLink => Page.Locator("header a[href='/login']");

    // "/" is resolved against the BaseURL set once in BaseTest (from appsettings.json)
    [AllureStep("Open home page")]
    public async Task OpenAsync() =>
        await Page.GotoAsync("/", new() { WaitUntil = WaitUntilState.DOMContentLoaded });

    [AllureStep("Click 'Signup / Login'")]
    public async Task GoToLoginAsync() => await LoginLink.ClickAsync();

    [AllureStep("Go to Products")]
    public async Task GoToProductsAsync() => await Page.Locator("header a[href='/products']").ClickAsync();

    [AllureStep("Logout")]
    public async Task LogoutAsync() => await Page.Locator("header a[href='/logout']").ClickAsync();
}
