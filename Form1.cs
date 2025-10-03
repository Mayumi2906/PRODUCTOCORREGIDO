using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRODUCTOCORREGIDO
{
    public partial class Form1 : Form
    {
        private Repositorio<Estudiante> _repositorio = new Repositorio<Estudiante>();
        public Form1()
        {
            InitializeComponent();
            ActualizarDisplay();
        }

        private void ActualizarDisplay()
        {
            lstEstudiantes.Items.Clear();

            if (_repositorio.Count == 0)
            {
                lstEstudiantes.Items.Add("Lista vacía. Máx: 10 estudiantes.");
                return;
            }

            for (int i = 0; i < _repositorio.Count; i++)
            {
                lstEstudiantes.Items.Add($"[{i}] - {_repositorio.GetItem(i).ToString()}");
            }
        }

        private void btnPromedio_Click(object sender, EventArgs e)
        {
            if (_repositorio.Count == 0)
            {
                MessageBox.Show("No hay estudiantes para calcular el promedio.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                double promedio = _repositorio.CalcularPromedioCalificaciones();
                MessageBox.Show($"PROMEDIO GENERAL DE CALIFICACIONES: {promedio:F2}", "Promedio Calculado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Error de operación: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIndiceElimar.Text, out int indice))
            {
                MessageBox.Show("ERROR: Ingrese el índice numérico a eliminar en el último campo.", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_repositorio.Eliminar(indice))
            {
                MessageBox.Show($"Elemento en el índice {indice} eliminado.", "Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("ERROR: Índice fuera de rango o lista vacía.", "Error de Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            txtIndiceElimar.Clear();
            ActualizarDisplay();
        }

        private void btnRegistrar_Click_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                !int.TryParse(txtEdad.Text, out int edad) ||
                !double.TryParse(txtCalificacion.Text, out double calificacion))
            {
                MessageBox.Show("ERROR: Complete todos los campos con datos válidos.", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Estudiante nuevo = new Estudiante
            {
                Id = id,
                Nombre = txtNombre.Text,
                Edad = edad,
                Calificacion = calificacion
            };

            if (_repositorio.Agregar(nuevo))
            {
                MessageBox.Show($"Estudiante '{nuevo.Nombre}' registrado. Total: {_repositorio.Count}", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtId.Clear(); txtNombre.Clear(); txtEdad.Clear(); txtCalificacion.Clear();
            }
            else
            {
                MessageBox.Show("ERROR: El arreglo está lleno (Máximo son 10 personas a agregar).", "Error de Capacidad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            ActualizarDisplay();
        }

        private void btnBuscar_Click_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIndiceElimar.Text, out int idBuscar))
            {
                MessageBox.Show("ERROR: Ingrese un ID válido para buscar en el último campo.", "Error de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            Estudiante encontrado = _repositorio.BuscarRecursivo(estudiante => estudiante.Id == idBuscar);

            if (encontrado != null)
            {
                MessageBox.Show($"ENCONTRADO: {encontrado.Nombre} (Calificación: {encontrado.Calificacion:F2})", "Búsqueda Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);


                for (int i = 0; i < _repositorio.Count; i++)
                {
                    if (_repositorio.GetItem(i).Id == idBuscar)
                    {
                        lstEstudiantes.SelectedIndex = i;
                        break;
                    }
                }
            }
            else
            {
                MessageBox.Show($"ID {idBuscar} NO encontrado.", "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                lstEstudiantes.ClearSelected();
            }
            txtIndiceElimar.Clear();
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void txtEdad_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtIndiceElimar_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
