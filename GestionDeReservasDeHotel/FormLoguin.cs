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
    public partial class FormLoguin : Form
    {
        private const string claveDeIngreso = "hotel2024";
        public FormLoguin()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonAceptar_Click(object sender, EventArgs e)
        {
            if(textBoxContraseña.Text == claveDeIngreso)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Clave de acceso incorrecta. Inténtalo de nuevo.", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxContraseña.Clear(); // Limpia el campo de texto
                textBoxContraseña.Focus(); // Vuelve a poner el foco en el TextBox
            }

        }

        private void buttonCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
