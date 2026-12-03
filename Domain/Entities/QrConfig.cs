namespace MenuQr.Api.Domain.Entities;

public sealed class QrConfig
{
    public Guid Id { get; set; }
    public Guid RestaurantId { get; set; }
    public string Label { get; set; } = "Menú Principal";
    public string TableNumber { get; set; } = string.Empty;
    public string FgColor { get; set; } = "#1C1917";
    public string BgColor { get; set; } = "#FFFFFF";
    public bool IncludeFrame { get; set; } = true;
    public string FrameText { get; set; } = "Escanea para ver nuestro menú";
    public long ScanCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
