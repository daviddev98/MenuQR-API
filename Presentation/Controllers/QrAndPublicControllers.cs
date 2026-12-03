using MenuQr.Api.Application.DTOs;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Presentation.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenuQr.Api.Presentation.Controllers;

[ApiController]
[Authorize]
[Route("api/restaurants/{restaurantId:guid}/qr")]
public sealed class QrController(IQrService qrService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<QrConfigResponse>> Get(Guid restaurantId, CancellationToken ct)
        => Ok(await qrService.GetConfigAsync(User.GetRequiredUserId(), restaurantId, ct));

    [HttpPut]
    public async Task<ActionResult<QrConfigResponse>> Update(
        Guid restaurantId,
        [FromBody] UpdateQrConfigRequest request,
        CancellationToken ct)
        => Ok(await qrService.UpdateConfigAsync(User.GetRequiredUserId(), restaurantId, request, ct));
}

[ApiController]
[Authorize]
[Route("api/restaurants/{restaurantId:guid}/events")]
public sealed class AuditEventsController(IAuditEventService auditService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AuditEventResponse>>> GetEvents(
        Guid restaurantId,
        [FromQuery] int limit = 50,
        CancellationToken ct = default)
        => Ok(await auditService.GetRestaurantEventsAsync(User.GetRequiredUserId(), restaurantId, limit, ct));
}

[ApiController]
[AllowAnonymous]
[Route("api/public/menus")]
public sealed class PublicMenuController(IPublicMenuService publicMenuService) : ControllerBase
{
    [HttpGet("{slug}")]
    public async Task<ActionResult<PublicMenuResponse>> GetBySlug(string slug, CancellationToken ct)
        => Ok(await publicMenuService.GetBySlugAsync(slug, ct));

    [HttpPost("{slug}/scan")]
    public async Task<ActionResult<ScanQrResponse>> RecordScan(
        string slug,
        [FromBody] ScanQrRequest? request,
        CancellationToken ct)
        => Ok(await publicMenuService.RecordScanAsync(slug, request?.TableNumber, ct));
}
