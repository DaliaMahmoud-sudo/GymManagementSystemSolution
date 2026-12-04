using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModel.plan
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; }

        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }=default!;
    }
}
