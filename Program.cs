using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IPhoneShopSystem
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
            // No single "main" form: logout opens a new login form, so the app
            // must keep running until every form is closed.
            Application.Idle += (sender, e) =>
            {
                if (Application.OpenForms.Count == 0) Application.Exit();
            };
            new Form1().Show();
            Application.Run();
        }
    }
}
