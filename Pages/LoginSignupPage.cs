using Allure.NUnit.Attributes;

namespace PlaywrightPom.Pages;

public class LoginSignupPage : BasePage
{
    public LoginSignupPage(IPage page) : base(page) { }

    public ILocator LoginError => Page.Locator("form[action='/login'] p");
    public ILocator SignupError => Page.Locator("form[action='/signup'] p");

    [AllureStep("Start signup")]
    public async Task StartSignupAsync(string name, string email)
    {
        await Qa("signup-name").FillAsync(name);
        await Qa("signup-email").FillAsync(email);
        await Qa("signup-button").ClickAsync();
    }

    [AllureStep("Login")]
    public async Task LoginAsync(string email, string password)
    {
        await Qa("login-email").FillAsync(email);
        await Qa("login-password").FillAsync(password);
        await Qa("login-button").ClickAsync();
    }
}
