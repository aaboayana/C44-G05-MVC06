namespace GymManagementDL.Entities;

public class Plan:BaseEntity
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int DurationDays { get; set; } 
    public decimal Price { get; set; } 
    public bool IsActive { get; set; } 
    
    #region Membership Relationship

    public ICollection<MemberShip> MemberShips { get; set; } = null!;

    #endregion
}