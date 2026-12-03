namespace MenuQr.Api.Domain.Entities;

public sealed class DietaryTag
{
    public short Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Color { get; set; } = "#16A34A";
}
