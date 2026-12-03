using MenuQr.Api.Application.DTOs;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Presentation.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenuQr.Api.Presentation.Controllers;

[ApiController]
[Authorize]
[Route("api/restaurants/{restaurantId:guid}/categories")]
public sealed class CategoriesController(ICategoryService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> GetAll(Guid restaurantId, CancellationToken ct)
        => Ok(await service.GetByRestaurantAsync(User.GetRequiredUserId(), restaurantId, ct));

    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> Create(
        Guid restaurantId,
        [FromBody] CreateCategoryRequest request,
        CancellationToken ct)
    {
        var created = await service.CreateAsync(User.GetRequiredUserId(), restaurantId, request, ct);
        return Created(string.Empty, created);
    }

    [HttpPut("{categoryId:guid}")]
    public async Task<ActionResult<CategoryResponse>> Update(
        Guid restaurantId,
        Guid categoryId,
        [FromBody] UpdateCategoryRequest request,
        CancellationToken ct)
        => Ok(await service.UpdateAsync(User.GetRequiredUserId(), restaurantId, categoryId, request, ct));

    [HttpPatch("{categoryId:guid}/reorder")]
    public async Task<IActionResult> Reorder(
        Guid restaurantId,
        Guid categoryId,
        [FromBody] ReorderCategoryRequest request,
        CancellationToken ct)
    {
        await service.ReorderAsync(User.GetRequiredUserId(), restaurantId, categoryId, request.Direction, ct);
        return NoContent();
    }

    [HttpDelete("{categoryId:guid}")]
    public async Task<IActionResult> Delete(Guid restaurantId, Guid categoryId, CancellationToken ct)
    {
        await service.DeleteAsync(User.GetRequiredUserId(), restaurantId, categoryId, ct);
        return NoContent();
    }
}
