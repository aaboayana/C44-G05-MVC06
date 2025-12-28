namespace GymManagementDL.Entities;

public class Category:BaseEntity
{
    public string Name { get; set; } = null!;

    #region Session Relationship

    public ICollection<Session> Sessions { get; set; } = null!;

    #endregion
}