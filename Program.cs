using System;
using System.Windows.Forms;

namespace MaintenanceTracker
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            using (var context = new MaintenanceContext())
            {
                context.Database.EnsureCreated();
                SeedData.Initialize(context);
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}