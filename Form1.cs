using System;
using System.Drawing;
using System.Windows.Forms;

namespace TAREA1
{
    public partial class Form1 : Form
    {
        // Variable para contar las tareas agregadas
        private int totalTareas = 0;

        public Form1()
        {
            InitializeComponent(); // Carga los componentes visuales del formulario
        }

        // Evento que se ejecuta al cargar el formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Gestión de Tareas Pendientes - Karen";
            this.BackColor = Color.MistyRose;
            ActualizarContador();
        }

        // Botón que agrega una tarea a la lista
        private void btnAgregarTarea_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTarea.Text))
            {
                MessageBox.Show("Por favor escribe una tarea antes de agregarla.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                lstTareas.Items.Add(txtTarea.Text.Trim());
                txtTarea.Clear();
                txtTarea.Focus();
                totalTareas++;
                ActualizarContador();
            }
        }

        // Botón que elimina la tarea seleccionada
        private void btnEliminarTarea_Click(object sender, EventArgs e)
        {
            if (lstTareas.SelectedIndex != -1)
            {
                lstTareas.Items.RemoveAt(lstTareas.SelectedIndex);
                totalTareas--;
                ActualizarContador();
            }
            else
            {
                MessageBox.Show("Selecciona una tarea para eliminar.", "Sin selección",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Botón que limpia toda la lista de tareas
        private void btnLimpiarLista_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Deseas eliminar todas las tareas de la lista?",
                "Confirmar limpieza",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                lstTareas.Items.Clear();
                totalTareas = 0;
                ActualizarContador();
            }
        }

        // Método para actualizar el contador de tareas
        private void ActualizarContador()
        {
            lblContador.Text = "Total de tareas: " + totalTareas.ToString();
        }
    }
}
