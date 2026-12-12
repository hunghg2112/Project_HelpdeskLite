// File: Program.cs
using System;
using System.Windows.Forms;
using HelpdeskLite.GUI;

namespace HelpdeskLite
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}