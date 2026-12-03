using MenuQr.Api.Application.DTOs;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Presentation.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenuQr.Api.Presentation.Controllers;

[ApiController]
[Authorize]
[Route("api/restaurants/{restaurantId:guid}/items")]
public sealed class MenuItemsController(IMenuItemService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MenuItemResponse>>> GetAll(Guid restaurantId, CancellationToken ct)
        => Ok(await service.GetByRestaurantAsync(User.GetRequiredUserId(), restaurantId, ct));

    [HttpPost]
    public async Task<ActionResult<MenuItemResponse>> Create(
        Guid restaurantId,
        [FromBody] CreateMenuItemRequest request,
        CancellationToken ct)
    {
        var created = await service.CreateAsync(User.GetRequiredUserId(), restaurantId, request, ct);
        return Created(string.Empty, created);
    }

    [HttpPut("{itemId:guid}")]
    public async Task<ActionResult<MenuItemResponse>> Update(
        Guid restaurantId,
        Guid itemId,
        [FromBody] UpdateMenuItemRequest request,
        CancellationToken ct)
        => Ok(await service.UpdateAsync(User.GetRequiredUserId(), restaurantId, itemId, request, ct));

    [HttpPatch("{itemId:guid}/flags")]
    public async Task<ActionResult<MenuItemResponse>> ToggleFlags(
        Guid restaurantId,
        Guid itemId,
        [FromBody] ToggleItemFlagsRequest request,
        CancellationToken ct)
        => Ok(await service.ToggleFlagsAsync(User.GetRequiredUserId(), restaurantId, itemId, request, ct));

    [HttpDelete("{itemId:guid}")]
    public async Task<IActionResult> Delete(Guid restaurantId, Guid itemId, CancellationToken ct)
    {
        await service.DeleteAsync(User.GetRequiredUserId(), restaurantId, itemId, ct);
        return NoContent();
    }
}
