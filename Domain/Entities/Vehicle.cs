namespace Bakheel.Entities;

using Bakheel.Domain.Entities;



public class VehicleEntity : SoftDeleteEntity
{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public ICollection<VehicleEntity> Vehicle { get; set; } = [];
    public required string PasswordHash { get; set; }
}
