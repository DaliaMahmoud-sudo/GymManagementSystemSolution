using GymManagementSystem.Entities.Enum;

namespace GymManagementSystem.Entities
{
    public class Traineer : GymUser
    {
        public DateOnly HireDate { get; set; }
        public specialties Specialties { get; set; }

        public ICollection<Sessions> Sessions { get; set; } = default!;


    }
}
