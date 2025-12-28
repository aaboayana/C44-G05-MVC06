using System.ComponentModel.DataAnnotations;

namespace GymManagementBLL.ViewModels.MemberViewModels;

public class HealthRecordViewModel
{
    [Required(ErrorMessage = "Height Is Required")]
    [Range(0.1,300,ErrorMessage = "Height Must be Greater Than 0 And Less Than 300")]
    public decimal Height { get; set; }
    
    [Range(0.1,500,ErrorMessage = "Weight Must be Greater Than 0 And Less Than 300")]
    [Required(ErrorMessage = "Weight Is Required")]

    public decimal Weight { get; set; }

    [Required(ErrorMessage = "BloodType Is Required")]
    [StringLength(3,ErrorMessage = "Blood Type Must Be 3 Char Or Less")]
    public string BloodType { get; set; } = null!;
    public string? Note { get; set; } 
    
}