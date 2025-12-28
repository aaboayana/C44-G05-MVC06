using System.ComponentModel.DataAnnotations;

namespace GymManagementBLL.ViewModels.PlanViewModels;

public class PlanToUpdateViewModel
{

    [Required(ErrorMessage = "Name is required")]
    [StringLength(50,MinimumLength = 2,ErrorMessage = "Name Must Be Between 2 And 50 Char")]
    public string Name { get; set; } = null!;
    
    [Required(ErrorMessage = "Description is required")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 100 characters")]
    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "Duration Day is required")]
    [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
    public int DurationDays { get; set; }

    
    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, 10000, ErrorMessage = "Price must be greater than 0")]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

}