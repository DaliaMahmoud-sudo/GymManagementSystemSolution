using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class MembershipsConfiguration : IEntityTypeConfiguration<Memberships>
    {
        public void Configure(EntityTypeBuilder<Memberships> builder)
        {
            builder.HasOne(s => s.Plan)
          .WithMany(t => t.PlansSubscribtions)
          .HasForeignKey(s => s.PlanId)
          .OnDelete(DeleteBehavior.Restrict);


        builder.HasOne(s => s.Member)
            .WithMany(t => t.MembershipSubscriptions)
            .HasForeignKey(s => s.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
    }
}
