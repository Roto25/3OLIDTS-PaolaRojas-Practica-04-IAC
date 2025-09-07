using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace _3OLIDTS_PaolaRojas_Practica_04_IAC
{
    public partial class Form1 : Form
    {
        private readonly string ruta = @"C:\Users\monse\OneDrive\Documentos\3OLIDTS2025.txt";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbApellidos.Clear();
            tbNombre.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
            tbNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar campos antes de guardar
            if (string.IsNullOrWhiteSpace(tbNombre.Text) ||
                string.IsNullOrWhiteSpace(tbApellidos.Text) ||
                string.IsNullOrWhiteSpace(tbTelefono.Text) ||
                string.IsNullOrWhiteSpace(tbEstatura.Text) ||
                string.IsNullOrWhiteSpace(tbEdad.Text) ||
                (!rbFemenino.Checked && !rbMasculino.Checked))
            {
                MessageBox.Show("Por favor, complete todos los campos antes de guardar.",
                                "Campos incompletos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            string genero = rbFemenino.Checked ? "Femenino" : "Masculino";

            // Construir datos usando StringBuilder
            StringBuilder datos = new StringBuilder();
            datos.AppendLine($"Nombre: {tbNombre.Text}");
            datos.AppendLine($"Apellidos: {tbApellidos.Text}");
            datos.AppendLine($"Teléfono: {tbTelefono.Text}");
            datos.AppendLine($"Estatura: {tbEstatura.Text}");
            datos.AppendLine($"Edad: {tbEdad.Text}");
            datos.AppendLine($"Género: {genero}");

            // Mostrar datos en pantalla
            MessageBox.Show(datos.ToString(),
                            "Valores ingresados",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            try
            {
                // Guardar datos en archivo
                using (StreamWriter writer = new StreamWriter(ruta, true, Encoding.UTF8))
                {
                    writer.WriteLine(datos.ToString());
                    writer.WriteLine(new string('-', 40)); // separador
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al guardar los datos:\n{ex.Message}",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        // Métodos de eventos no utilizados (pueden eliminarse si no se usan)
        private void label1_Click(object sender, EventArgs e) { }
        private void radioButton1_CheckedChanged(object sender, EventArgs e) { }
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { }
        private void tbNombre_TextChanged(object sender, EventArgs e) { }
    }
}
