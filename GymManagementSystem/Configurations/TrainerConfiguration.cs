using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class TrainerConfiguration : GymUserConfiguration<Traineer>, IEntityTypeConfiguration<Traineer>
    {
        public void Configure(EntityTypeBuilder<Traineer> builder)
        {
            builder.Property(t => t.HireDate)
                .HasColumnType("date");
            builder.Property(t => t.Specialties)
                .HasConversion<string>()
                .HasMaxLength(50);
            base.Configure(builder);
        }
    }
}
