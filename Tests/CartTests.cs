using Allure.Net.Commons;
using Allure.NUnit;
using Allure.NUnit.Attributes;

namespace PlaywrightPom.Tests;

[TestFixture, AllureNUnit]
[AllureSuite("Shopping"), AllureFeature("Cart")]
public class CartTests : BaseTest
{
    [Test, AllureSeverity(SeverityLevel.critical)]
    public async Task AddProduct_AppearsInCart()
    {
        await RegisterNewUserAsync();
        await Home.GoToProductsAsync();

        var name = await Products.AddProductAsync(0);
        await Products.ViewCartAsync();

        await Expect(Cart.RowWithProduct(name)).ToBeVisibleAsync();
        await TakeScreenshotAsync("Cart with product");
    }

    [Test, AllureSeverity(SeverityLevel.normal)]
    public async Task AddTwoProducts_CartHasTwoRows()
    {
        await RegisterNewUserAsync();
        await Home.GoToProductsAsync();

        await Products.AddProductAsync(0);
        await Products.ContinueShoppingAsync();
        await Products.AddProductAsync(1);
        await Products.ViewCartAsync();

        await Expect(Cart.Rows).ToHaveCountAsync(2);
    }
}
