using MediatR;
using RentalSoftware.Application.Software.Dtos;

namespace RentalSoftware.Application.Software.Queries.DownloadSoftware;

public record DownloadSoftwareQuery(Guid Id) : IRequest<SoftwareFileResult>;