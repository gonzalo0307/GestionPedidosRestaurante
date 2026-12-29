using System;
using System.Windows.Forms;

namespace Presentacion
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var acceso = new FrmAcceso())
            {
                if (acceso.ShowDialog() != DialogResult.OK)
                    return;

                Application.Run(new FrmPrincipal(acceso.Operador));
            }
        }
    }
}
