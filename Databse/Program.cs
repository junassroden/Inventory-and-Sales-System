using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
// You might need a using statement for the RedFramework's namespace if it's external

namespace Restail_POS
{
    static class Program
    {
        // -------------------------------------------------------------
        // **STEP 1: Declare the static variable**
        // You must define 'red_framework'. Replace 'RedFrameworkType' with the actual class name.
        // Assuming it's initialized elsewhere, or is a static-only accessor.
        // If it needs to be instantiated, uncomment the next line and adjust the type:
        // private static RedFrameworkType red_framework = new RedFrameworkType(); 
        // -------------------------------------------------------------

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());

            // Optional: set DataDirectory if using .mdf relative to EXE
            // var dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            // AppDomain.CurrentDomain.SetData("DataDirectory", dataDir);

            // **STEP 2: Correct the lambda syntax and use the defined variable**
            Application.ApplicationExit += (_, __) => Restail_POS.AppDb.Dispose();
        }
    }
}