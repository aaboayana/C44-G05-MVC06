using System.ComponentModel.DataAnnotations;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementDL.Entities.Enums;

namespace GymManagementBLL.ViewModels.SessionViewModels;

public class CreateSessionViewModel
{
    [Required(ErrorMessage = "Description is required")]
    [StringLength(500,MinimumLength = 10,ErrorMessage = "Description Must Be Between 10 And 500 Char")]
    [Display(Name = "Description")]
    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "Capacity is required")]
    [Range(0,25,ErrorMessage = "Capacity Must Be Between 0 And 25 ")]
    [Display(Name = "Capacity")]
    public int Capacity { get; set; }
    
    
    [Required(ErrorMessage = "Start Date is required")]
    [Display(Name = "Start Date & Time")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "End Date is required")]
    [Display(Name = "End Date & Time")]
    public DateTime EndDate { get; set; }


    [Required(ErrorMessage = "Trainer is required")]
    [Display(Name = "Trainer")]
    public int TrainerId { get; set; } 
    
    [Required(ErrorMessage = "Category is required")]
    [Display(Name = "Category & Time")]
    public int CategoryId { get; set; } 
    
}