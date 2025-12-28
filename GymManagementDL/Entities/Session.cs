namespace GymManagementDL.Entities;

public class Session:BaseEntity
{
    public string Description { get; set; } = null!;
    public int Capacity { get; set; } 
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    #region Category Relationship

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    #endregion
    
    #region Trainer Relationship

    public int TrainerId { get; set; }
    public Trainer Trainer { get; set; } = null!;

    #endregion
    
    #region MemberSession Relationship

    public ICollection<MemberSession> MemberSessions { get; set; } = null!;

    #endregion
}