using System.ComponentModel.DataAnnotations;
using GymManagementDL.Entities.Enums;

namespace GymManagementBLL.ViewModels.TrainerViewModels;

public class TrainerToUpdateViewModel
{

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Format")]//validation
    [DataType(dataType:DataType.EmailAddress)]//ui hint
    [StringLength(50,MinimumLength = 5,ErrorMessage = "Email Must Be Between 5 And 50 Char")]

    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Phone is required")]
    [Phone(ErrorMessage = "Invalid Phone Format")]
    [RegularExpression(@"^(010|011,012,015)\d{8}$",ErrorMessage = "Phone Must be Valid Egyptian Number")]
    [DataType(DataType.PhoneNumber)]
    public string Phone { get; set; } = null!;
    

    [Required(ErrorMessage = "Building Number Is required")]
    [Range(1,9000,ErrorMessage = "Building Number Must Be Between 1 and 9000")]

    public int BuildingNumber { get; set; }

    [Required(ErrorMessage = "Street Is required")]
    [StringLength(30,MinimumLength = 2,ErrorMessage = "Street Must Be Between 2 and 30")]
    public string Street { get; set; } = null!;
    
    [Required(ErrorMessage = "City Is required")]
    [StringLength(30,MinimumLength = 2,ErrorMessage = "City Must Be Between 2 and 30")]
    [RegularExpression(@"^[a-zA-z\s]+$",ErrorMessage = "City Can Contain Only Letter And Spaces")]

    public string City { get; set; } = null!;
    
    [Required(ErrorMessage = "Specialty Is required")]
    [EnumDataType(typeof(Specialties))]
    public Specialties Specialties { get; set; }
}