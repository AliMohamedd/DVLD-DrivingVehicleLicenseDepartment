using DVLD_Presentation.Applications.Application_Types;
using DVLD_Presentation.Login;
using DVLD_Presentation.People;
using DVLD_Presentation.Tests.Test_Types;
using DVLD_Presentation.Users;
using System;
using System.Windows.Forms;

namespace DVLD_Presentation
{
    internal static class App
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
            //Application.Run(new frmListTestTypes());
        }
    }
}
