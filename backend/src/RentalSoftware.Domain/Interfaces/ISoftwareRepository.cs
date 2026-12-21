using RentalSoftware.Domain.Entities;

namespace RentalSoftware.Domain.Interfaces;

public interface ISoftwareRepository
{
    Task<List<Software>> GetAllPublishedAsync(CancellationToken ct = default);
    Task<List<Software>> GetAllAsync(CancellationToken ct = default);
    Task<Software?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Software software, CancellationToken ct = default);
    void Remove(Software software);
}