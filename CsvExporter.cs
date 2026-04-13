using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MaintenanceTracker
{
    public static class CsvExporter
    {
        public static void Export(string path, IEnumerable<string> lines)
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }
    }
}