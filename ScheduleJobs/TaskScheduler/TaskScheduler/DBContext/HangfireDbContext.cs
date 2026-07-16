using Microsoft.EntityFrameworkCore;

namespace TaskScheduler.DBContext
{
    public class HangfireDbContext : DbContext
    {
        public HangfireDbContext(DbContextOptions<HangfireDbContext> options) : base(options) { }

        // Define DbSets for your entities here
        // public DbSet<TaskModel> Tasks { get; set; }
    }
}
