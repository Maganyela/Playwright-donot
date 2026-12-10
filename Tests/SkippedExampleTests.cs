using Allure.NUnit;
using Allure.NUnit.Attributes;

namespace PlaywrightPom.Tests;

/// <summary>
/// Shows how a SKIPPED test still gets a screenshot + video.
/// Use Assert.Ignore(...) inside the test (not the [Ignore] attribute): with
/// [Ignore] NUnit never starts the test, so there is no browser to capture.
/// </summary>
[TestFixture, AllureNUnit]
[AllureSuite("Shopping"), AllureFeature("Coupons")]
public class SkippedExampleTests : BaseTest
{
    [Test]
    public async Task ApplyCoupon_NotImplementedYet()
    {
        await Home.OpenAsync();
        Assert.Ignore("Coupon feature is not available on the site yet");
    }
}
