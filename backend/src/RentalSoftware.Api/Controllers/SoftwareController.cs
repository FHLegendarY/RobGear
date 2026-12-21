using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalSoftware.Application.Software.Dtos;
using RentalSoftware.Application.Software.Queries.DownloadSoftware;
using RentalSoftware.Application.Software.Queries.GetAllSoftware;
using RentalSoftware.Application.Software.Queries.GetSoftwareById;

namespace RentalSoftware.Api.Controllers;

[ApiController]
[Route("api/software")]
[Authorize]
public class SoftwareController : ControllerBase
{
    private readonly IMediator _mediator;

    public SoftwareController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<List<SoftwareDto>>> GetAll(CancellationToken ct)
    {
        var items = await _mediator.Send(new GetAllSoftwareQuery(), ct);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SoftwareDto>> GetById(Guid id, CancellationToken ct)
    {
        var item = await _mediator.Send(new GetSoftwareByIdQuery(id), ct);
        return Ok(item);
    }

    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> Download(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DownloadSoftwareQuery(id), ct);
        Response.Headers["X-Accel-Buffering"] = "no";
        return File(result.Stream, result.ContentType, result.FileName);
    }
}