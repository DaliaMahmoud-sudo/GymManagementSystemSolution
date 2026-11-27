using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementSystem.Entities
{
    public class Memberships : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MemberId
        {
            get; set;
        }
        public Member Member { get; set; }
        public int PlanId
        {
            get; set;
        }
        public Plan Plan { get; set; }
        public DateOnly CreatedAt { get; set; }

        public DateOnly? UpdatedAt { get; set; }

        [NotMapped]

        public string status => StartDate > DateTime.Now ? "UpComing" : EndDate < DateTime.Now ? "Expired" : "Active";

    }
}
