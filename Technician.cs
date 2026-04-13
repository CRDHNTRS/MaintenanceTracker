using System.Collections.Generic;

namespace MaintenanceTracker
{
    public class Technician
    {
        public int TechnicianId { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }

        public List<WorkOrder> WorkOrders { get; set; } = new();
    }
}