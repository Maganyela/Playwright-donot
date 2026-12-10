using System.Text.RegularExpressions;
using Allure.Net.Commons;
using Allure.NUnit.Attributes;
using Microsoft.Playwright.NUnit;
using NUnit.Framework.Interfaces;
using PlaywrightPom.Config;
using PlaywrightPom.Helpers;
using PlaywrightPom.Models;
using PlaywrightPom.Pages;

namespace PlaywrightPom.Tests;

/// <summary>
/// PageTest gives every test its own isolated BrowserContext + Page, so tests
/// can safely run in parallel. Each test also gets its own video.
/// </summary>
[Parallelizable(ParallelScope.All)]
public abstract class BaseTest : PageTest
{
    protected HomePage Home = null!;
    protected LoginSignupPage Auth = null!;
    protected SignupPage Signup = null!;
    protected ProductsPage Products = null!;
    protected CartPage Cart = null!;
    protected CheckoutPage Checkout = null!;
    protected PaymentPage Payment = null!;

    public override BrowserNewContextOptions ContextOptions()
    {
        var options = new BrowserNewContextOptions
        {
            BaseURL = TestConfig.BaseUrl,          // the ONLY place the URL is applied
            ViewportSize = new() { Width = 1366, Height = 768 },
            IgnoreHTTPSErrors = true,
            Locale = "en-US"
        };

        if (TestConfig.RecordVideo)
            options.RecordVideoDir = TestConfig.VideoTempDir;

        return options;
    }

    [SetUp]
    public async Task InitPages()
    {
        // Block ads, analytics and Google Fonts: they slow pages down, cause overlays
        // and make screenshots wait for fonts that never arrive on a slow connection.
        var blocked = new Regex(
            "googlesyndication|doubleclick|googleadservices|adservice|googletagmanager|google-analytics|fonts\\.googleapis|fonts\\.gstatic");
        await Context.RouteAsync("**/*", async route =>
        {
            if (blocked.IsMatch(route.Request.Url)) await route.AbortAsync();
            else await route.ContinueAsync();
        });

        Page.SetDefaultTimeout(TestConfig.DefaultTimeoutMs);
        Page.SetDefaultNavigationTimeout(TestConfig.NavigationTimeoutMs);

        Home = new HomePage(Page);
        Auth = new LoginSignupPage(Page);
        Signup = new SignupPage(Page);
        Products = new ProductsPage(Page);
        Cart = new CartPage(Page);
        Checkout = new CheckoutPage(Page);
        Payment = new PaymentPage(Page);
    }

    /// <summary>
    /// Runs after EVERY test: screenshot (passed / failed / skipped) and video,
    /// both saved to disk and attached to the Allure report.
    /// </summary>
    [TearDown]
    public async Task CaptureEvidence()
    {
        var test = TestContext.CurrentContext.Test;
        var status = TestContext.CurrentContext.Result.Outcome.Status switch
        {
            TestStatus.Passed => "Passed",
            TestStatus.Failed => "Failed",
            TestStatus.Skipped => "Skipped",
            _ => "Inconclusive"
        };

        // 1) Final screenshot
        try
        {
            if (status != "Passed" || TestConfig.ScreenshotOnPass)
                await TakeScreenshotAsync($"{status.ToUpper()} - {test.Name}", status);
        }
        catch (Exception ex) { TestContext.WriteLine($"Screenshot failed: {ex.Message}"); }

        // 2) Video (file is only finalised once the page is closed)
        try
        {
            var video = Page.Video;
            if (TestConfig.RecordVideo && video != null)
            {
                await Page.CloseAsync();

                var dir = Path.Combine(TestConfig.VideoDir, status);
                Directory.CreateDirectory(dir);
                var dest = Path.Combine(dir, $"{Safe(test.Name)}_{DateTime.Now:HHmmssfff}.webm");

                await video.SaveAsAsync(dest);
                await video.DeleteAsync();   // remove the temp copy

                AllureApi.AddAttachment($"Video - {test.Name}", "video/webm", await File.ReadAllBytesAsync(dest), ".webm");
            }
        }
        catch (Exception ex) { TestContext.WriteLine($"Video failed: {ex.Message}"); }
    }

    /// <summary>
    /// Full-page screenshot, saved to screenshots/&lt;folder&gt;/ and attached to Allure.
    /// Call it anywhere in a test: await TakeScreenshotAsync("step name");
    /// </summary>
    protected async Task TakeScreenshotAsync(string name, string folder = "Steps")
    {
        var bytes = await Page.ScreenshotAsync(new() { FullPage = true, Timeout = 60_000 });

        var dir = Path.Combine(TestConfig.ScreenshotDir, folder);
        Directory.CreateDirectory(dir);
        await File.WriteAllBytesAsync(Path.Combine(dir, $"{Safe(name)}_{DateTime.Now:HHmmssfff}.png"), bytes);

        AllureApi.AddAttachment(name, "image/png", bytes, ".png");
    }

    private static string Safe(string s) => Regex.Replace(s, @"[^\w\-]+", "_");

    // ---------- shared flows (data comes from Excel) ----------

    [AllureStep("Register a new user")]
    protected async Task<TestUser> RegisterNewUserAsync(string userKey = "NewUser")
    {
        var user = TestDataProvider.GetUser(userKey);

        await Home.OpenAsync();
        await Home.GoToLoginAsync();
        await Auth.StartSignupAsync(user.Name, user.Email);
        await Signup.FillAccountInfoAsync(user);
        await Signup.SubmitAsync();
        await Expect(Signup.AccountCreatedTitle).ToBeVisibleAsync();
        await Signup.ContinueAsync();
        await Expect(Home.LoggedInLabel).ToContainTextAsync(user.Name);
        return user;
    }

    [AllureStep("Login as {user.Email}")]
    protected async Task LoginAsync(TestUser user)
    {
        await Home.GoToLoginAsync();
        await Auth.LoginAsync(user.Email, user.Password);
        await Expect(Home.LoggedInLabel).ToContainTextAsync(user.Name);
    }
}
