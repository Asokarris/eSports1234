using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; // utilizamos isto para usar nas logs

namespace eSports.Methods
{
    public static class Logs
    {
        // Logs live next to the executable (works from any working directory).
        public static string LogDirectory
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs"); }
        }

        public static string GetLogFilePath(DateTime date)
        {
            return Path.Combine(LogDirectory, $"crash_{date:yyyy-MM-dd}.log");
        }

        public static void LogCrash(Exception ex, bool IsTerminantig = false)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
                string logEntry =
                    $"==================== CRASH REPORT ====================\r\n" +
                    $"Time:        {timestamp}\r\n" +
                    $"Terminating: {IsTerminantig}\r\n" +
                    $"Exception:   {ex}\r\n" +
                    $"======================================================\r\n\r\n";

                // Newest entry goes to the top of the file, previous content is preserved.
                string logFilePath = GetLogFilePath(DateTime.Now);
                Directory.CreateDirectory(LogDirectory);

                string oldContent = File.Exists(logFilePath) ? File.ReadAllText(logFilePath) : string.Empty;
                File.WriteAllText(logFilePath, logEntry + oldContent);
            }
            catch (Exception logEx)
            {
                // If logging fails, show a message box as a last resort
                MessageBox.Show($"Failed to log crash: {logEx.Message}", "Logging Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
