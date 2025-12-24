using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolRooms.Entities;

namespace SchoolRooms.DAL.Configurations
{
    public class RoomConfigurations : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.Property(r => r.No)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(r => r.Description)
                .HasMaxLength(250);
        }
    }
}
