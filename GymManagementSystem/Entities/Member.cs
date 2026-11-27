namespace GymManagementSystem.Entities
{
    public class Member : GymUser
    {
        public string? photo { get; set; }

        public ICollection<Memberships> MembershipSubscriptions { get; set; }= default!;
    }
}
