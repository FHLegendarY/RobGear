using MediatR;
using RentalSoftware.Application.Software.Dtos;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Software.Queries.GetAllSoftware;

public class GetAllSoftwareQueryHandler : IRequestHandler<GetAllSoftwareQuery, List<SoftwareDto>>
{
    private readonly ISoftwareRepository _software;

    public GetAllSoftwareQueryHandler(ISoftwareRepository software)
    {
        _software = software;
    }

    public async Task<List<SoftwareDto>> Handle(GetAllSoftwareQuery request, CancellationToken ct)
    {
        var items = await _software.GetAllPublishedAsync(ct);
        return items.Select(SoftwareDto.FromEntity).ToList();
    }
}