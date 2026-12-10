using Allure.NUnit.Attributes;

namespace PlaywrightPom.Pages;

public class CheckoutPage : BasePage
{
    public CheckoutPage(IPage page) : base(page) { }

    public ILocator DeliveryAddress => Page.Locator("#address_delivery");

    [AllureStep("Add order comment and place order")]
    public async Task PlaceOrderAsync(string comment)
    {
        await Page.Locator("textarea[name='message']").FillAsync(comment);
        await Page.Locator("a[href='/payment']").ClickAsync();
    }
}
