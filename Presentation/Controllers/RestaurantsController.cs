using MenuQr.Api.Application.DTOs;
using MenuQr.Api.Application.Interfaces;
using MenuQr.Api.Presentation.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenuQr.Api.Presentation.Controllers;

[ApiController]
[Authorize]
[Route("api/restaurants")]
public sealed class RestaurantsController(IRestaurantService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RestaurantResponse>>> GetAll(CancellationToken ct)
        => Ok(await service.GetOwnerRestaurantsAsync(User.GetRequiredUserId(), ct));

    [HttpGet("summary")]
    public async Task<ActionResult<IReadOnlyList<RestaurantSummaryResponse>>> GetSummaries(CancellationToken ct)
        => Ok(await service.GetOwnerSummariesAsync(User.GetRequiredUserId(), ct));

    [HttpGet("{restaurantId:guid}")]
    public async Task<ActionResult<RestaurantResponse>> GetById(Guid restaurantId, CancellationToken ct)
        => Ok(await service.GetByIdAsync(User.GetRequiredUserId(), restaurantId, ct));

    [HttpPost]
    public async Task<ActionResult<RestaurantResponse>> Create([FromBody] CreateRestaurantRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(User.GetRequiredUserId(), request, ct);
        return CreatedAtAction(nameof(GetById), new { restaurantId = created.Id }, created);
    }

    [HttpPut("{restaurantId:guid}")]
    public async Task<ActionResult<RestaurantResponse>> Update(
        Guid restaurantId,
        [FromBody] UpdateRestaurantRequest request,
        CancellationToken ct)
        => Ok(await service.UpdateAsync(User.GetRequiredUserId(), restaurantId, request, ct));

    [HttpDelete("{restaurantId:guid}")]
    public async Task<IActionResult> Delete(Guid restaurantId, CancellationToken ct)
    {
        await service.DeleteAsync(User.GetRequiredUserId(), restaurantId, ct);
        return NoContent();
    }
}
