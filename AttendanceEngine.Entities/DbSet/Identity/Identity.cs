using System.ComponentModel.DataAnnotations;

namespace AttendanceEngine.Entities.DbSet.Identity;

public class Identity
{
    [Key]
    public Guid Id { get; set; }
    public required float[] Embeddings { get; set; }
}