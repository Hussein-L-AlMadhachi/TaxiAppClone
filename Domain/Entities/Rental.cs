namespace Bakheel.Domain.Entities;

using Bakheel.Domain.Enums;



public class RentalEntity : BaseEntity
{
    public required DateOnly StartDate { get; set; }
    public required DateOnly EndDate { get; set; }
    public required decimal TotalPrice { get; set; }
    public required RentalStatus Status { get; set; }
}
