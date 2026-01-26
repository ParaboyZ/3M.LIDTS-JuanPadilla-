using System;
using System.Windows.Forms;

namespace _3M.LIDTS_JuanPadilla_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.AcceptButton = butAceptar;
            this.CancelButton = butCancelar;
        }

        private void butAceptar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("El campo de nombre no puede estar vacío.",
                                "Error de Validación",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                tbNombre.Focus();
                return;
            }

            MessageBox.Show($"Hola Bienvenido: {nombre}",
                            "Programacion Avanzada",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private void butCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}