using System;
using System.Windows.Forms;

namespace LectorNFC
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Ahora Form1 es visible porque comparten el mismo namespace
            Application.Run(new Form1());
        }
    }
}