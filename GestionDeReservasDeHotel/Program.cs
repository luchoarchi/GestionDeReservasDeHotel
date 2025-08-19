using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionDeReservasDeHotel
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
            FormLoguin formLoguin = new FormLoguin();
            if (formLoguin.ShowDialog() == DialogResult.OK)
            {
                // Si el login fue exitoso, muestra el formulario principal
                Application.Run(new Form1());
                //_contenedora = new Contenedora();
            }
            else
            {
                // Si el login falló o fue cancelado, cierra la aplicación
                Application.Exit();
            }
            
        }
    }
}
