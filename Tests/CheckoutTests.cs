using Allure.Net.Commons;
using Allure.NUnit;
using Allure.NUnit.Attributes;
using PlaywrightPom.Helpers;

namespace PlaywrightPom.Tests;

[TestFixture, AllureNUnit]
[AllureSuite("Shopping"), AllureFeature("Checkout")]
public class CheckoutTests : BaseTest
{
    [Test, AllureSeverity(SeverityLevel.blocker)]
    [AllureDescription("Full journey: register > add product > checkout > pay > logout")]
    public async Task EndToEnd_Register_Buy_Logout()
    {
        var user = await RegisterNewUserAsync();
        var payment = TestDataProvider.GetPayment();          // from Excel

        await Home.GoToProductsAsync();
        var product = await Products.AddProductAsync(0);
        await Products.ViewCartAsync();
        await Expect(Cart.RowWithProduct(product)).ToBeVisibleAsync();

        await Cart.ProceedToCheckoutAsync();
        await Expect(Checkout.DeliveryAddress).ToContainTextAsync(user.Address);
        await TakeScreenshotAsync("Checkout page");
        await Checkout.PlaceOrderAsync(payment.OrderComment);

        await Payment.PayAsync(payment, user.Name);
        await Expect(Payment.OrderPlacedTitle).ToBeVisibleAsync();
        await TakeScreenshotAsync("Order placed");

        await Home.OpenAsync();
        await Home.LogoutAsync();
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/login"));
    }
}
