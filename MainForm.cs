// Main code
using System;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MaintenanceTracker
{
    public class MainForm : Form
    {
        private Button btnTechSummary = new() { Text = "Technician Summary", Width = 200 };
        private Button btnAvgTime = new() { Text = "Avg Completion Time", Width = 200 };
        private Button btnStatus = new() { Text = "Status Report", Width = 200 };
        private Button btnWeekly = new() { Text = "Weekly Hours", Width = 200 };
        private Button btnTop = new() { Text = "Top Performer", Width = 200 };

        private TextBox output = new()
        {
            Multiline = true,
            Dock = DockStyle.Bottom,
            Height = 300,
            ScrollBars = ScrollBars.Vertical
        };

        public MainForm()
        {
            Text = "Maintenance Tracker";
            Width = 800;
            Height = 600;

            var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 120 };

            panel.Controls.AddRange(new Control[]
            {
                btnTechSummary, btnAvgTime, btnStatus, btnWeekly, btnTop
            });

            Controls.Add(panel);
            Controls.Add(output);

            btnTechSummary.Click += (s, e) => ShowTechSummary();
            btnAvgTime.Click += (s, e) => ShowAvgTime();
            btnStatus.Click += (s, e) => ShowStatus();
            btnWeekly.Click += (s, e) => ShowWeekly();
            btnTop.Click += (s, e) => ShowTop();
        }

        private MaintenanceContext GetContext() => new MaintenanceContext();

        // 1. Technician Summary
        private void ShowTechSummary()
        {
            using var db = GetContext();

            var result = db.WorkOrders
                .GroupBy(w => w.Technician.Name)
                .Select(g => new
                {
                    Name = g.Key,
                    Orders = g.Count(),
                    AvgHours = g.Average(x => x.HoursWorked)
                }).ToList();

            StringBuilder sb = new();
            sb.AppendLine("=== Technician Summary ===");

            foreach (var r in result)
                sb.AppendLine($"{r.Name} | Orders: {r.Orders} | Avg Hours: {r.AvgHours:F2}");

            output.Text = sb.ToString();
        }

        // 2. Avg Completion Time
        private void ShowAvgTime()
        {
            using var db = GetContext();

            var result = db.WorkOrders
                .Where(w => w.Status == "Closed" && w.CompletionDate != null)
                .GroupBy(w => w.Technician.Name)
                .Select(g => new
                {
                    Name = g.Key,
                    AvgDays = g.Average(x =>
                        (x.CompletionDate.Value - x.RequestDate).TotalDays)
                }).ToList();

            output.Text = "=== Avg Completion Time ===\n" +
                string.Join("\n", result.Select(r =>
                $"{r.Name}: {r.AvgDays:F2} days"));
        }

        // 3. Status
        private void ShowStatus()
        {
            using var db = GetContext();

            var result = db.WorkOrders
                .GroupBy(w => w.Status)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToList();

            output.Text = "=== Status Summary ===\n" +
                string.Join("\n", result.Select(r => $"{r.Key}: {r.Count}"));
        }

        // 4. Weekly Hours
        private void ShowWeekly()
        {
            using var db = GetContext();

            var cal = System.Globalization.CultureInfo.CurrentCulture.Calendar;

            var result = db.WorkOrders
                .GroupBy(w => cal.GetWeekOfYear(w.RequestDate,
                    System.Globalization.CalendarWeekRule.FirstDay,
                    DayOfWeek.Monday))
                .Select(g => new
                {
                    Week = g.Key,
                    Hours = g.Sum(x => x.HoursWorked)
                })
                .OrderBy(x => x.Week)
                .ToList();

            output.Text = "=== Weekly Hours ===\n" +
                string.Join("\n", result.Select(r =>
                $"Week {r.Week}: {r.Hours:F2} hrs"));
        }

        // 5. Top Performer
        private void ShowTop()
        {
            using var db = GetContext();

            var top = db.WorkOrders
                .Where(w => w.Status == "Closed" && w.CompletionDate != null)
                .GroupBy(w => w.Technician.Name)
                .Select(g => new
                {
                    Name = g.Key,
                    AvgDays = g.Average(x =>
                        (x.CompletionDate.Value - x.RequestDate).TotalDays)
                })
                .OrderBy(x => x.AvgDays)
                .FirstOrDefault();

            output.Text =
                $"Top Performer: {top?.Name} ({top?.AvgDays:F2} days)";
        }
    }
}