using MediatR;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Application.Software.Dtos;
using RentalSoftware.Domain.Entities;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Software.Commands.UploadSoftware;

public class UploadSoftwareCommandHandler : IRequestHandler<UploadSoftwareCommand, SoftwareDto>
{
    private readonly ISoftwareRepository _software;
    private readonly IFileStorageService _storage;
    private readonly IUnitOfWork _uow;

    public UploadSoftwareCommandHandler(
        ISoftwareRepository software,
        IFileStorageService storage,
        IUnitOfWork uow)
    {
        _software = software;
        _storage = storage;
        _uow = uow;
    }

    public async Task<SoftwareDto> Handle(UploadSoftwareCommand request, CancellationToken ct)
    {
        var storedFileName = await _storage.SaveAsync(request.FileContent, request.OriginalFileName, ct);

        var entity = new Domain.Entities.Software(
            request.Name,
            request.Description,
            storedFileName,
            request.Version,
            request.FileSize);

        await _software.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return SoftwareDto.FromEntity(entity);
    }
}