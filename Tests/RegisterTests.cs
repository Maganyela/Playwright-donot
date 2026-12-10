using Allure.Net.Commons;
using Allure.NUnit;
using Allure.NUnit.Attributes;
using PlaywrightPom.Models;

namespace PlaywrightPom.Tests;

[TestFixture, AllureNUnit]
[AllureSuite("Authentication"), AllureFeature("Register")]
public class RegisterTests : BaseTest
{
    [Test, AllureSeverity(SeverityLevel.critical)]
    [AllureDescription("A new user can register and is logged in automatically")]
    public async Task Register_NewUser_IsLoggedIn()
    {
        var user = await RegisterNewUserAsync();
        await TakeScreenshotAsync("After registration");
        await Expect(Home.LoggedInLabel).ToContainTextAsync(user.Name);
    }

    [Test, AllureSeverity(SeverityLevel.normal)]
    public async Task Register_ExistingEmail_ShowsError()
    {
        var user = await RegisterNewUserAsync();
        await Home.LogoutAsync();

        await Home.GoToLoginAsync();
        await Auth.StartSignupAsync(user.Name, user.Email);
        await Expect(Auth.SignupError).ToContainTextAsync("Email Address already exist");
    }
}
