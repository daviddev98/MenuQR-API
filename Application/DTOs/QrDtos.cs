using System.ComponentModel.DataAnnotations;

namespace MenuQr.Api.Application.DTOs;

public sealed record UpdateQrConfigRequest(
    [Required, MaxLength(80)] string Label,
    [MaxLength(40)] string? TableNumber,
    [Required, RegularExpression("^#[0-9A-Fa-f]{6}$")] string FgColor,
    [Required, RegularExpression("^#[0-9A-Fa-f]{6}$")] string BgColor,
    bool IncludeFrame,
    [Required, MaxLength(140)] string FrameText
);

public sealed record QrConfigResponse(
    Guid Id,
    Guid RestaurantId,
    string Label,
    string TableNumber,
    string FgColor,
    string BgColor,
    bool IncludeFrame,
    string FrameText,
    long ScanCount,
    DateTimeOffset UpdatedAt
);
