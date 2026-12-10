namespace PlaywrightPom.Models;

/// <summary>Filled from the "Users" sheet of TestData.xlsx - no hard-coded values.</summary>
public record TestUser
{
    public string Key { get; init; } = "";
    public string Name { get; init; } = "";
    public string Email { get; init; } = "";
    public string Password { get; init; } = "";
    public string FirstName { get; init; } = "";
    public string LastName { get; init; } = "";
    public string Company { get; init; } = "";
    public string Address { get; init; } = "";
    public string Country { get; init; } = "";
    public string State { get; init; } = "";
    public string City { get; init; } = "";
    public string Zip { get; init; } = "";
    public string Mobile { get; init; } = "";
}
