using GymManagementDL.Entities.Enums;

namespace GymManagementDL.Entities;

public class Trainer:GymUser
{
    public Specialties Specialties { get; set; }
    //hiredate ==createdat of baseentity

    #region Session Relationship

    public ICollection<Session> Sessions { get; set; } = null!;
    
    #endregion
}