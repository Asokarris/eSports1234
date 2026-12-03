using eSports.Methods;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace eSports
{
    public static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 2. Background Thread / Fatal AppDomain crashes
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                Exception ex = e.ExceptionObject as Exception
                    ?? new Exception($"Non-CLS fatal error: {e.ExceptionObject}");
                Logs.LogCrash(ex, e.IsTerminating);
            };

            // 3. Unobserved Task / Async crashes (collected by GC)
            TaskScheduler.UnobservedTaskException += (sender, e) =>
            {
                Logs.LogCrash( e.Exception);
                e.SetObserved(); // Prevents the process from crashing on unobserved task errors
            };

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) =>
            {
                Logs.LogCrash(e.Exception);
                MessageBox.Show("An unexpected error occurred and was written to the log:\r\n" + e.Exception.Message,
                    "eSports", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };


            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }

    }
}
