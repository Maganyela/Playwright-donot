using Allure.NUnit.Attributes;
using PlaywrightPom.Models;

namespace PlaywrightPom.Pages;

public class SignupPage : BasePage
{
    public SignupPage(IPage page) : base(page) { }

    public ILocator AccountCreatedTitle => Qa("account-created");

    [AllureStep("Fill account information")]
    public async Task FillAccountInfoAsync(TestUser u)
    {
        await Page.Locator("#id_gender1").CheckAsync();
        await Qa("password").FillAsync(u.Password);
        await Qa("days").SelectOptionAsync("10");
        await Qa("months").SelectOptionAsync("5");
        await Qa("years").SelectOptionAsync("1990");
        await Qa("first_name").FillAsync(u.FirstName);
        await Qa("last_name").FillAsync(u.LastName);
        await Qa("company").FillAsync(u.Company);
        await Qa("address").FillAsync(u.Address);
        await Qa("country").SelectOptionAsync(u.Country);
        await Qa("state").FillAsync(u.State);
        await Qa("city").FillAsync(u.City);
        await Qa("zipcode").FillAsync(u.Zip);
        await Qa("mobile_number").FillAsync(u.Mobile);
    }

    [AllureStep("Create account")]
    public async Task SubmitAsync() => await Qa("create-account").ClickAsync();

    [AllureStep("Continue after account created")]
    public async Task ContinueAsync() => await Qa("continue-button").ClickAsync();
}
