namespace JwtWithIdentity.Models.Entities.Common;

public abstract class BaseEntity : IBaseEntity
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int Id { get ; set ; }
}
