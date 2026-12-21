using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalSoftware.Application.Software.Commands.DeleteSoftware;
using RentalSoftware.Application.Software.Commands.UploadSoftware;
using RentalSoftware.Application.Software.Dtos;

namespace RentalSoftware.Api.Controllers;

[ApiController]
[Route("api/admin/software")]
[Authorize(Roles = "Admin")]
public class AdminSoftwareController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminSoftwareController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [RequestSizeLimit(200_000_000)]
    [RequestFormLimits(MultipartBodyLengthLimit = 200_000_000)]
    public async Task<ActionResult<SoftwareDto>> Upload(
        [FromForm] IFormFile file,
        [FromForm] string name,
        [FromForm] string description,
        [FromForm] string version,
        CancellationToken ct)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new { error = "File is required." });
        }

        await using var stream = file.OpenReadStream();
        var command = new UploadSoftwareCommand(
            name,
            description,
            version,
            stream,
            file.FileName,
            file.Length);

        var dto = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(SoftwareController.GetById),
            new { controller = "Software", id = dto.Id }, dto);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteSoftwareCommand(id), ct);
        return NoContent();
    }
}