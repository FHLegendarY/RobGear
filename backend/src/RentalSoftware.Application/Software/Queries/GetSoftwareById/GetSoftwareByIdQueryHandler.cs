using MediatR;
using RentalSoftware.Application.Software.Dtos;
using RentalSoftware.Domain.Exceptions;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Software.Queries.GetSoftwareById;

public class GetSoftwareByIdQueryHandler : IRequestHandler<GetSoftwareByIdQuery, SoftwareDto>
{
    private readonly ISoftwareRepository _software;

    public GetSoftwareByIdQueryHandler(ISoftwareRepository software)
    {
        _software = software;
    }

    public async Task<SoftwareDto> Handle(GetSoftwareByIdQuery request, CancellationToken ct)
    {
        var item = await _software.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException($"Software '{request.Id}' not found.");

        return SoftwareDto.FromEntity(item);
    }
}