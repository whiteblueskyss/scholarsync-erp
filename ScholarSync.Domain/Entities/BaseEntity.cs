namespace ScholarSync.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; set; }
    //public Guid CreatedBy { get; set; }
    //public Guid UpdatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Also we can configure for different region. servier will host in contry that may won't match with bst. 
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    
}
