using System;
using System.Windows.Forms;
using sistema_de_parqueo2.Presentacion;

namespace sistema_de_parqueo2
{
    internal static class Program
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