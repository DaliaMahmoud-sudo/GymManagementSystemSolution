using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class MemberConfigurations : GymUserConfiguration<Member>, IEntityTypeConfiguration<Member>
    {
                public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(m => m.photo)
                .HasMaxLength(255)
                .IsUnicode(false);

                base.Configure(builder);
        }
    }
}
