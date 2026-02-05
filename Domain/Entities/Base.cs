namespace Bakheel.Domain.Entities;



public class BaseEntity
{
    public required int Id {get; set;}
    public required DateTime CreatedAt{ get; set; }
    public required DateTime UpdatedAt{ get; set; }
}



public class SoftDeleteEntity : BaseEntity
{
    public required bool IsDeleted{ get; set; } = false;
}


