using Allure.NUnit.Attributes;

namespace PlaywrightPom.Pages;

public class CartPage : BasePage
{
    public CartPage(IPage page) : base(page) { }

    public ILocator Rows => Page.Locator("#cart_info_table tbody tr");

    public ILocator RowWithProduct(string name) =>
        Rows.Filter(new() { HasText = name });

    [AllureStep("Proceed to checkout")]
    public async Task ProceedToCheckoutAsync() => await Page.Locator("a.check_out").ClickAsync();
}
