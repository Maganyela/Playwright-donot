using Allure.Net.Commons;
using Allure.NUnit;
using Allure.NUnit.Attributes;
using PlaywrightPom.Helpers;

namespace PlaywrightPom.Tests;

[TestFixture, AllureNUnit]
[AllureSuite("Authentication"), AllureFeature("Login / Logout")]
public class LoginLogoutTests : BaseTest
{
    [Test, AllureSeverity(SeverityLevel.critical)]
    public async Task Login_ValidCredentials_Succeeds()
    {
        var user = await RegisterNewUserAsync();
        await Home.LogoutAsync();

        await LoginAsync(user);
        await TakeScreenshotAsync("Logged in");
    }

    [Test, AllureSeverity(SeverityLevel.normal)]
    public async Task Login_InvalidCredentials_ShowsError()
    {
        var bad = TestDataProvider.GetUser("InvalidUser");   // from Excel

        await Home.OpenAsync();
        await Home.GoToLoginAsync();
        await Auth.LoginAsync(bad.Email, bad.Password);
        await Expect(Auth.LoginError).ToContainTextAsync("incorrect");
    }

    [Test, AllureSeverity(SeverityLevel.critical)]
    public async Task Logout_ReturnsToLoginPage()
    {
        await RegisterNewUserAsync();
        await Home.LogoutAsync();

        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/login"));
        await Expect(Home.LoggedInLabel).ToHaveCountAsync(0);
    }
}
