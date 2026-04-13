// order format
using System;

namespace MaintenanceTracker
{
    public class WorkOrder
    {
        public int WorkOrderId { get; set; }

        public int TechnicianId { get; set; }
        public Technician Technician { get; set; }

        public DateTime RequestDate { get; set; }
        public DateTime? CompletionDate { get; set; }

        public string Status { get; set; }
        public double HoursWorked { get; set; }
    }
}