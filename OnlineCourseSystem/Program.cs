using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnlineCourseSystem
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                Application.Run(new OnlineCourseSystem.Forms.frmLogin());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Startup error");
            }
        }
    }
}
