using Microsoft.EntityFrameworkCore;
using RentalSoftware.Domain.Entities;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Infrastructure.Persistence.Repositories;

public class SoftwareRepository : ISoftwareRepository
{
    private readonly AppDbContext _db;

    public SoftwareRepository(AppDbContext db) => _db = db;

    public Task<List<Software>> GetAllPublishedAsync(CancellationToken ct = default) =>
        _db.Software
            .Where(s => s.IsPublished)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(ct);

    public Task<List<Software>> GetAllAsync(CancellationToken ct = default) =>
        _db.Software
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(ct);

    public Task<Software?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Software.FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task AddAsync(Software software, CancellationToken ct = default) =>
        await _db.Software.AddAsync(software, ct);

    public void Remove(Software software) => _db.Software.Remove(software);
}