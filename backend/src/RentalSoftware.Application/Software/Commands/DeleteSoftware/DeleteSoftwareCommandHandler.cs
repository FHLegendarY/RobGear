using MediatR;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Exceptions;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Software.Commands.DeleteSoftware;

public class DeleteSoftwareCommandHandler : IRequestHandler<DeleteSoftwareCommand>
{
    private readonly ISoftwareRepository _software;
    private readonly IFileStorageService _storage;
    private readonly IUnitOfWork _uow;

    public DeleteSoftwareCommandHandler(
        ISoftwareRepository software,
        IFileStorageService storage,
        IUnitOfWork uow)
    {
        _software = software;
        _storage = storage;
        _uow = uow;
    }

    public async Task Handle(DeleteSoftwareCommand request, CancellationToken ct)
    {
        var item = await _software.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException($"Software '{request.Id}' not found.");

        _software.Remove(item);
        await _uow.SaveChangesAsync(ct);

        await _storage.DeleteAsync(item.FileName, ct);
    }
}