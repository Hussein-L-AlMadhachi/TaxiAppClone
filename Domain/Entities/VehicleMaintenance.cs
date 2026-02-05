namespace Bakheel.Entities;

using Bakheel.Domain.Entities;



public class VehicleMaintenanceEntity : BaseEntity
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
}
