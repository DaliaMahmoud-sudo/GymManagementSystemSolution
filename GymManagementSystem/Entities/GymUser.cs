using GymManagementSystem.Entities.Enum;

namespace GymManagementSystem.Entities
{
    public abstract class GymUser : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        
        public string Phone { get; set; }

        public Address address { get; set; }

       

        public DateOnly DateOfBirth { get; set; }

      

        public gender Gender { get; set; }
        
    }
}
