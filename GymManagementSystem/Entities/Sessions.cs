namespace GymManagementSystem.Entities
{
    public class Sessions : BaseEntity
    {
        public string Description { get; set; }

        public int Capacity { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int TraineerId { get; set; }
        
        public Traineer Traineer { get; set; }

        public DateOnly CreatedAt { get; set; }
        public DateOnly? UpdatedAt { get; set; }

    }
}
