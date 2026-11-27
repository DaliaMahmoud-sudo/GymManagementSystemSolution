namespace GymManagementSystem.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public DateOnly CreatedAt { get; set; }
        public DateOnly? UpdatedAt { get; set; }

        public decimal Price { get; set; }
        public int DurationDays { get; set; }


        public ICollection<Memberships> PlansSubscribtions { get; set; } = default!;


    }
}
