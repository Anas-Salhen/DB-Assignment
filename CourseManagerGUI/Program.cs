using System;
using System.Windows.Forms;

namespace CourseManagerGUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Classic boilerplate that works on all versions of .NET
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Launch the custom form we just built
            Application.Run(new MainForm());
        }
    }
}