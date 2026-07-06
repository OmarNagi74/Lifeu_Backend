namespace StudyApp.Domain.Entities;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public int? UserId { get; set; } // Nullable to support global seed/default data or multi-user context
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
