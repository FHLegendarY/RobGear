namespace RentalSoftware.Domain.Entities;

public class Software
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public string FileName { get; private set; } = null!;
    public string Version { get; private set; } = null!;
    public long SizeBytes { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public bool IsPublished { get; private set; }

    private Software() { }

    public Software(string name, string description, string fileName, string version, long sizeBytes)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        FileName = fileName;
        Version = version;
        SizeBytes = sizeBytes;
        CreatedAt = DateTime.UtcNow;
        IsPublished = true;
    }

    public void Unpublish() => IsPublished = false;
    public void Publish() => IsPublished = true;
}