using GymManagementSystem.Entities.Enum;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModel.Member
{
    public class MemberUpdateViewModel
    {
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone number is required.")]
        public string PhoneNumber { get; set; } = default!;

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; } = default!;
        [Required(ErrorMessage = "Gender is required.")]
        [EnumDataType(typeof(gender), ErrorMessage = "Invalid gender value.")]


        public gender gender { get; set; } = default!;
        [Required(ErrorMessage = "Address is required.")]

        public int BuildingNo { get; set; } = default!;
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
    }
}
