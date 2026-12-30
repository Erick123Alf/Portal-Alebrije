using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Portal_Alebrije
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var splash = new Splash())
            {
                splash.ShowDialog();
            }

            using (var politicas = new Politicas())
            {
                if (politicas.ShowDialog() != DialogResult.OK)
                    return;
            }

            try
            {
                SeguridadAdmin.PrepararAlmacen();
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo preparar el acceso de administrador.");
                return;
            }

            using (var acceso = new AccesoAdministrador())
            {
                if (acceso.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new Form1());       
        }

    }
}
