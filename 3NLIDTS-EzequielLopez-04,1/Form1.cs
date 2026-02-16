using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_EzequielLopez_04_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbNombre.Text) ||
       string.IsNullOrWhiteSpace(tbApellidos.Text) ||
       string.IsNullOrWhiteSpace(tbEdad.Text) ||
       string.IsNullOrWhiteSpace(tbTelefono.Text) ||
       string.IsNullOrWhiteSpace(tbEstatura.Text))
            {
                MessageBox.Show("Complete todos los campos antes de guardar.",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }


                string nombre = tbNombre.Text;
            string apellidos = tbApellidos.Text;
            string edad = tbEdad.Text;
            string estatura = tbEstatura.Text;
            string telefono = tbTelefono.Text;
            string genero = "";
            if (rbHombre.Checked)
            {
                genero = "Hombre";
            }
            else if (rbMujer.Checked)
            {
                genero = "Mujer";
            }
            string datos = $"Nombre:{nombre}\r\n Apellido:{apellidos}:\r\n" + $"Edad:{edad}\r\n " +
                $"Estatura:{estatura}\r\n Telefono:{telefono}\r\n" + $"Genero:{genero}";



        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            tbNombre.Clear();
            tbApellidos.Clear();
            tbEdad.Clear();
            tbTelefono.Clear();
            tbEstatura.Clear();

            rbHombre.Checked = false;
            rbMujer.Checked = false;

            tbNombre.Focus();
        }
    }
}
