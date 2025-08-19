using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionDeReservasDeHotel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cargarUnaReservaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCargarReserva formCargarReserva = new FormCargarReserva();
            formCargarReserva.MdiParent = this;
            formCargarReserva.Show();
        }

        private void listadoDeReservasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormListadoDeReservas formListadoDeReservas = new FormListadoDeReservas();
            formListadoDeReservas.MdiParent = this;
            formListadoDeReservas.Show();
        }

        private void informesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormInformes formInformes = new FormInformes();
            formInformes.MdiParent = this;
            formInformes.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
