using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[ApiController]
[Route("api/hizmetler")]
public sealed class ServicesApiController(ClinicCatalog catalog) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ClinicServiceDto>>> Get(
        [FromQuery, Range(5, 480)] int? enFazlaDakika, CancellationToken cancellationToken) =>
        Ok(await catalog.ListAsync(enFazlaDakika, cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClinicServiceDto>> Get(
        [FromRoute, Range(1, int.MaxValue)] int id, CancellationToken cancellationToken)
    {
        var item = await catalog.FindAsync(id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }
}
