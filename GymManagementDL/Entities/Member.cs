namespace GymManagementDL.Entities;

public class Member:GymUser
{
    //Join Date==CreatedAt
    public string? Photo { get; set; }

    #region HealthRecord relationship

    public HealthRecord HealthRecord { get; set; } = null!;
    

    #endregion

    #region Membership Relationship

    public ICollection<MemberShip> MemberShips { get; set; } = null!;

    #endregion
    
    #region MemberSession Relationship

    public ICollection<MemberSession> MemberSessions { get; set; } = null!;

    #endregion

}