namespace MenuQr.Api.Domain.Entities;

public sealed class Restaurant
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CuisineType { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public string CoverUrl { get; set; } = string.Empty;
    public string PrimaryColor { get; set; } = "#EA580C";
    public string CurrencyCode { get; set; } = "HNL";
    public string CurrencySymbol { get; set; } = "L";
    public string Phone { get; set; } = string.Empty;
    public string Whatsapp { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string OpeningHours { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
