using Allure.NUnit.Attributes;

namespace PlaywrightPom.Pages;

public class ProductsPage : BasePage
{
    public ProductsPage(IPage page) : base(page) { }

    private ILocator Cards => Page.Locator(".features_items .product-image-wrapper");
    private ILocator Modal => Page.Locator("#cartModal");

    /// <summary>Adds the product at the given index and returns its name.</summary>
    [AllureStep("Add product to cart")]
    public async Task<string> AddProductAsync(int index = 0)
    {
        // The site's add-to-cart handler is jQuery. On a slow connection the page can
        // be visible before jQuery is ready, and an early click does nothing.
        await WaitForSiteScriptsAsync();

        var card = Cards.Nth(index);
        await card.WaitForAsync();
        var name = (await card.Locator(".productinfo p").InnerTextAsync()).Trim();

        const int attempts = 3;
        for (var attempt = 1; ; attempt++)
        {
            await card.HoverAsync();
            await card.Locator(".product-overlay a.add-to-cart").ClickAsync();
            try
            {
                await Modal.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 20_000 });
                return name;
            }
            catch (TimeoutException) when (attempt < attempts)
            {
                // popup did not open -> click again
            }
        }
    }

    [AllureStep("Continue shopping")]
    public async Task ContinueShoppingAsync()
    {
        await Modal.Locator("button.close-modal").ClickAsync();
        await Modal.WaitForAsync(new() { State = WaitForSelectorState.Hidden });
    }

    [AllureStep("View cart")]
    public async Task ViewCartAsync() => await Modal.Locator("a[href='/view_cart']").ClickAsync();

    private async Task WaitForSiteScriptsAsync()
    {
        try
        {
            await Page.WaitForFunctionAsync("() => window.jQuery && window.jQuery.isReady",
                null, new() { Timeout = 30_000 });
        }
        catch (TimeoutException) { /* carry on; the retry loop below still protects us */ }
    }
}
