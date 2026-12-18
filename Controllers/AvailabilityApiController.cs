using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[ApiController]
[Route("api/uygun-saatler")]
public sealed class AvailabilityApiController(AppointmentScheduler scheduler) : ControllerBase
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<ActionResult<AvailabilityDto>> Get(
        [FromQuery, Range(1, int.MaxValue)] int hizmetId,
        [FromQuery, Required] DateOnly? tarih,
        [FromQuery, Range(1, int.MaxValue)] int? hekimId,
        CancellationToken cancellationToken)
    {
        if (tarih!.Value < scheduler.Today)
            return BadRequest(new ProblemDetails { Title = "Bugün veya sonraki bir gün seçin." });

        var availability = await scheduler.FindAsync(hizmetId, tarih.Value, hekimId, cancellationToken);
        return availability is null ? NotFound() : Ok(availability);
    }
}
