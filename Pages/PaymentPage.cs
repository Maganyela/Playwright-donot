using Allure.NUnit.Attributes;
using PlaywrightPom.Models;

namespace PlaywrightPom.Pages;

public class PaymentPage : BasePage
{
    public PaymentPage(IPage page) : base(page) { }

    public ILocator OrderPlacedTitle => Qa("order-placed");

    [AllureStep("Pay and confirm order")]
    public async Task PayAsync(PaymentInfo p, string fallbackName)
    {
        await Qa("name-on-card").FillAsync(string.IsNullOrWhiteSpace(p.NameOnCard) ? fallbackName : p.NameOnCard);
        await Qa("card-number").FillAsync(p.CardNumber);
        await Qa("cvc").FillAsync(p.Cvc);
        await Qa("expiry-month").FillAsync(p.ExpiryMonth);
        await Qa("expiry-year").FillAsync(p.ExpiryYear);
        await Qa("pay-button").ClickAsync();
    }
}
