using MediatR;
using RentalSoftware.Application.Software.Dtos;

namespace RentalSoftware.Application.Software.Commands.UploadSoftware;

public record UploadSoftwareCommand(
    string Name,
    string Description,
    string Version,
    Stream FileContent,
    string OriginalFileName,
    long FileSize) : IRequest<SoftwareDto>;