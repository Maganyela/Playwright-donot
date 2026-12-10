namespace PlaywrightPom.Models;

/// <summary>Filled from the "Payment" sheet of TestData.xlsx.</summary>
public record PaymentInfo
{
    public string NameOnCard { get; init; } = "";
    public string CardNumber { get; init; } = "";
    public string Cvc { get; init; } = "";
    public string ExpiryMonth { get; init; } = "";
    public string ExpiryYear { get; init; } = "";
    public string OrderComment { get; init; } = "";
}
