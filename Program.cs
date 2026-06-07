using System;
using System.Windows.Forms;
using HostelAllocationSystem.Forms;

namespace HostelAllocationSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}