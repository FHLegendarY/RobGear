using MediatR;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Application.Software.Dtos;
using RentalSoftware.Domain.Exceptions;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Software.Queries.DownloadSoftware;

public class DownloadSoftwareQueryHandler : IRequestHandler<DownloadSoftwareQuery, SoftwareFileResult>
{
    private readonly ISoftwareRepository _software;
    private readonly IFileStorageService _storage;

    public DownloadSoftwareQueryHandler(
        ISoftwareRepository software,
        IFileStorageService storage)
    {
        _software = software;
        _storage = storage;
    }

    public async Task<SoftwareFileResult> Handle(DownloadSoftwareQuery request, CancellationToken ct)
    {
        var item = await _software.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException($"Software '{request.Id}' not found.");

        if (!_storage.Exists(item.FileName))
        {
            throw new NotFoundException($"File for software '{item.Name}' not found on server.");
        }

        var stream = await _storage.OpenReadAsync(item.FileName, ct);
        return new SoftwareFileResult(stream, item.FileName, "application/octet-stream");
    }
}