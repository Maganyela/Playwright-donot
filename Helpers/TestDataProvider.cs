using PlaywrightPom.Models;

namespace PlaywrightPom.Helpers;

public static class TestDataProvider
{
    public static TestUser GetUser(string key)
    {
        var r = ExcelData.GetRow("Users", key);

        var email = r["Email"];
        if (r["MakeEmailUnique"].Equals("Yes", StringComparison.OrdinalIgnoreCase))
        {
            // qa.buyer@mailtest.com -> qa.buyer.1a2b3c4d@mailtest.com (unique per test, parallel safe)
            var at = email.IndexOf('@');
            email = $"{email[..at]}.{Guid.NewGuid():N}"[..(at + 9)] + email[at..];
        }

        return new TestUser
        {
            Key = key,
            Name = r["Name"],
            Email = email,
            Password = r["Password"],
            FirstName = r["FirstName"],
            LastName = r["LastName"],
            Company = r["Company"],
            Address = r["Address"],
            Country = r["Country"],
            State = r["State"],
            City = r["City"],
            Zip = r["Zip"],
            Mobile = r["Mobile"]
        };
    }

    public static PaymentInfo GetPayment(string key = "Default")
    {
        var r = ExcelData.GetRow("Payment", key);
        return new PaymentInfo
        {
            NameOnCard = r["NameOnCard"],
            CardNumber = r["CardNumber"],
            Cvc = r["Cvc"],
            ExpiryMonth = r["ExpiryMonth"],
            ExpiryYear = r["ExpiryYear"],
            OrderComment = r["OrderComment"]
        };
    }
}
