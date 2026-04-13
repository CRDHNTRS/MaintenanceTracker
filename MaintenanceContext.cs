using Microsoft.EntityFrameworkCore;

namespace MaintenanceTracker
{
    public class MaintenanceContext : DbContext
    {
        public DbSet<Technician> Technicians { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=Maintenance.db");
        }
    }
}