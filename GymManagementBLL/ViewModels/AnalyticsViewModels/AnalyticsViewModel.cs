namespace GymManagementBLL.ViewModels.AnalyticsViewModels;

public class AnalyticsViewModel
{
    public int TotalMember { get; set; }
    public int ActiveMember { get; set; }
    public int TotalTrainer { get; set; }
    public int UpcomingSession { get; set; }
    public int OngoingSession { get; set; }
    public int CompletedSession { get; set; }
    
}