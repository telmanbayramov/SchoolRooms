using Microsoft.EntityFrameworkCore;
using SchoolRooms.Entities;

namespace SchoolRooms.DAL.EFCore
{
    public class BackEndDbContext : DbContext
    {
        public BackEndDbContext(DbContextOptions<BackEndDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BackEndDbContext).Assembly);
        }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Floor> Floors { get; set; }
    }
}