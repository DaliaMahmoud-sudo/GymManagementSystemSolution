using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Sessions>
    {
        public void Configure(EntityTypeBuilder<Sessions> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(x=>x.CreatedAt).HasDefaultValueSql("getdate()");
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("CK_Sessions_Capacity", "Capacity Between 1 And 25");

                T.HasCheckConstraint("CK_Sessions_EndDate", "EndDate >= StartDate");

            }
            );

            builder.HasOne(s => s.Traineer)
                .WithMany(t => t.Sessions)
                .HasForeignKey(s => s.TraineerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
