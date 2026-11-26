using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SistemaGestionEmpleados
{
    public partial class Form1 : Form
    {
        private bool empleadoRegistrado = false;

        public Form1()
        {
            InitializeComponent();
            cmbGenero.SelectedIndex = 0;
        }

        private bool ValidarDatos()
        {
            DateTime nacimiento, ingreso;
            decimal salario;

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Escribe el nombre y el apellido del empleado.",
                    "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!DateTime.TryParse(txtNacimiento.Text, out nacimiento))
            {
                MessageBox.Show("Escribe una fecha de nacimiento válida (dd/mm/aaaa).");
                txtNacimiento.Focus();
                return false;
            }

            if (!DateTime.TryParse(txtIngreso.Text, out ingreso))
            {
                MessageBox.Show("Escribe una fecha de ingreso válida (dd/mm/aaaa).");
                txtIngreso.Focus();
                return false;
            }

            if (nacimiento.Date > DateTime.Today)
            {
                MessageBox.Show("La fecha de nacimiento no puede ser futura.");
                return false;
            }

            if (ingreso.Date > DateTime.Today)
            {
                MessageBox.Show("La fecha de ingreso no puede ser futura.");
                return false;
            }

            if (!decimal.TryParse(txtSalario.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out salario) || salario < 0)
            {
                MessageBox.Show("Ingresa un salario válido.");
                txtSalario.Focus();
                return false;
            }

            if (ingreso.Date < nacimiento.Date)
            {
                MessageBox.Show("La fecha de ingreso no puede ser anterior al nacimiento.");
                return false;
            }

            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;

            empleadoRegistrado = true;
            MessageBox.Show("La información del empleado se guardó correctamente.",
                "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            decimal salario;
            if (!decimal.TryParse(txtSalario.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out salario) || salario < 0)
            {
                MessageBox.Show("Escribe un salario válido antes de actualizar.");
                txtSalario.Focus();
                return;
            }

            MessageBox.Show("Salario actualizado: " +
                salario.ToString("C", CultureInfo.CurrentCulture),
                "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool ObtenerFecha(string texto, out DateTime fecha)
        {
            return DateTime.TryParse(texto, out fecha);
        }

        private void btnEdad_Click(object sender, EventArgs e)
        {
            DateTime nacimiento;
            if (!ObtenerFecha(txtNacimiento.Text, out nacimiento))
            {
                MessageBox.Show("Escribe primero una fecha de nacimiento válida.");
                return;
            }

            int edad = DateTime.Today.Year - nacimiento.Year;
            if (nacimiento.Date > DateTime.Today.AddYears(-edad)) edad--;
            txtResultadoEdad.Text = edad + " años";
        }

        private void btnAntiguedad_Click(object sender, EventArgs e)
        {
            DateTime ingreso;
            if (!ObtenerFecha(txtIngreso.Text, out ingreso))
            {
                MessageBox.Show("Escribe primero una fecha de ingreso válida.");
                return;
            }

            int anos = DateTime.Today.Year - ingreso.Year;
            if (ingreso.Date > DateTime.Today.AddYears(-anos)) anos--;
            txtResultadoAntiguedad.Text = anos + " años";
        }

        private void btnPrestaciones_Click(object sender, EventArgs e)
        {
            DateTime ingreso;
            decimal salario;

            if (!ObtenerFecha(txtIngreso.Text, out ingreso))
            {
                MessageBox.Show("Escribe una fecha de ingreso válida.");
                return;
            }

            if (!decimal.TryParse(txtSalario.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out salario) || salario < 0)
            {
                MessageBox.Show("Escribe un salario válido.");
                return;
            }

            int antiguedad = DateTime.Today.Year - ingreso.Year;
            if (ingreso.Date > DateTime.Today.AddYears(-antiguedad)) antiguedad--;

            decimal prestaciones = (antiguedad * salario) / 12m;
            txtResultadoPrestaciones.Text =
                prestaciones.ToString("C", CultureInfo.CurrentCulture);
        }

        private void btnFoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog abrir = new OpenFileDialog())
            {
                abrir.Title = "Seleccionar fotografía del empleado";
                abrir.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";
                if (abrir.ShowDialog() == DialogResult.OK)
                {
                    if (picEmpleado.Image != null) picEmpleado.Image.Dispose();
                    using (Image imagen = Image.FromFile(abrir.FileName))
                    {
                        picEmpleado.Image = new Bitmap(imagen);
                    }
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Deseas borrar la información del empleado?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes) LimpiarFormulario();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            cmbGenero.SelectedIndex = 0;
            txtNacimiento.Clear();
            txtIngreso.Clear();
            txtSalario.Clear();
            txtResultadoEdad.Clear();
            txtResultadoAntiguedad.Clear();
            txtResultadoPrestaciones.Clear();

            if (picEmpleado.Image != null)
            {
                picEmpleado.Image.Dispose();
                picEmpleado.Image = null;
            }

            empleadoRegistrado = false;
            txtNombre.Focus();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Evento de carga del formulario. Se conserva para el diseñador.
        }

    }
}

















      