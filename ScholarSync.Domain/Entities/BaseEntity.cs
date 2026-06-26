namespace ScholarSync.Domain.Entities;

public abstract class BaseEntity
{
    public long Id { get; set; }
    public long? CreatedBy { get; set; }
    public long? UpdatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Also we can configure for different region. servier will host in contry that may won't match with bst. 
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}
