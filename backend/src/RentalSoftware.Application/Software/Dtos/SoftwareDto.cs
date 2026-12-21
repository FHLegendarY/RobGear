using RentalSoftware.Domain.Entities;

namespace RentalSoftware.Application.Software.Dtos;

public record SoftwareDto(
    Guid Id,
    string Name,
    string Description,
    string Version,
    long SizeBytes,
    DateTime CreatedAt,
    bool IsPublished)
{
    public static SoftwareDto FromEntity(Domain.Entities.Software s) =>
        new(s.Id, s.Name, s.Description, s.Version, s.SizeBytes, s.CreatedAt, s.IsPublished);
}