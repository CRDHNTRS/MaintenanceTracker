// keeps info in system
using System;
using System.Linq;
using System.Collections.Generic;

namespace MaintenanceTracker
{
    public static class SeedData
    {
        public static void Initialize(MaintenanceContext context)
        {
            if (context.Technicians.Any()) return;

            var techs = new List<Technician>
            {
                new Technician { Name="Sarah Johnson", Department="HVAC" },
                new Technician { Name="James Lee", Department="Electrical" },
                new Technician { Name="Maria Hernandez", Department="Mechanical" }
            };

            context.Technicians.AddRange(techs);
            context.SaveChanges();

            var rnd = new Random();
            var orders = new List<WorkOrder>();

            foreach (var t in techs)
            {
                for (int i = 0; i < 12; i++)
                {
                    var request = DateTime.Now.AddDays(-rnd.Next(1, 30));
                    bool closed = rnd.Next(2) == 0;

                    orders.Add(new WorkOrder
                    {
                        TechnicianId = t.TechnicianId,
                        RequestDate = request,
                        CompletionDate = closed ? request.AddDays(rnd.Next(1, 6)) : null,
                        Status = closed ? "Closed" : "Open",
                        HoursWorked = Math.Round(rnd.NextDouble() * 8, 2)
                    });
                }
            }

            context.WorkOrders.AddRange(orders);
            context.SaveChanges();
        }
    }
}