using System;
using System.Windows.Forms;

namespace GestionTareasPendientes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAgregarTarea_Click(object sender, EventArgs e)
        {
            string tarea = txtTarea.Text.Trim();

            if (string.IsNullOrEmpty(tarea))
            {
                MessageBox.Show("Por favor ingrese una tarea.", "Campo vacío",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstTareas.Items.Add(tarea);
            txtTarea.Clear();
            txtTarea.Focus();
        }

        private void btnEliminarTarea_Click(object sender, EventArgs e)
        {
            if (lstTareas.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una tarea para eliminar.", "Sin selección",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstTareas.Items.RemoveAt(lstTareas.SelectedIndex);
        }

        private void btnLimpiarLista_Click(object sender, EventArgs e)
        {
            if (lstTareas.Items.Count == 0)
            {
                MessageBox.Show("La lista ya está vacía.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult res = MessageBox.Show("¿Desea limpiar toda la lista?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
                lstTareas.Items.Clear();
        }

        private void txtTarea_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btnAgregarTarea_Click(sender, e);
        }
    }
}