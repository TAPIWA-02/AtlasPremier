namespace AtlasPremier.Models
{
    public abstract class BaseEntity
    {
        // This links every record to a specific Agency
        public Guid TenantId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
