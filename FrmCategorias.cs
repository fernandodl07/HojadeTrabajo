using HojadeTrabajo.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HojadeTrabajo
{
    public partial class FrmCategorias : Form
    {
        private Form _formAnterior;
        public FrmCategorias(Form formAnterior)
        {
            InitializeComponent();
            _formAnterior = formAnterior;
            this.Load += FrmCategorias_Load;
        }
        private void CargarCategorias()
        {
            dgvCategorias.DataSource = null;
            dgvCategorias.DataSource = Program.Inventario.ObtenerCategorias();

            dgvCategorias.Columns["Id"].HeaderText = "ID";
            dgvCategorias.Columns["Nombre"].HeaderText = "Nombre";
        }
        private void FrmCategorias_Load(object sender, EventArgs e)
        {
            CargarCategorias();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombreCategoria.Text;
                Program.Inventario.CrearCategoria(nombre);

                MessageBox.Show("Categoría creada correctamente.");
                txtNombreCategoria.Clear();
                CargarCategorias();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCategorias.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione una categoría de la lista.");
                    return;
                }

                var categoria = dgvCategorias.CurrentRow.DataBoundItem as Categoria;
                if (categoria == null) return;

                string nuevoNombre = txtNombreCategoria.Text;

                Program.Inventario.EditarCategoria(categoria.Id, nuevoNombre);
                MessageBox.Show("Categoría actualizada correctamente.");
                CargarCategorias();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCategorias.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione una categoría de la lista.");
                    return;
                }

                var categoria = dgvCategorias.CurrentRow.DataBoundItem as Categoria;
                if (categoria == null) return;

                var confirm = MessageBox.Show(
                    $"¿Seguro que desea eliminar la categoría '{categoria.Nombre}'?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    Program.Inventario.EliminarCategoria(categoria.Id);
                    MessageBox.Show("Categoría eliminada correctamente.");
                    txtNombreCategoria.Clear();
                    CargarCategorias();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgvCategorias_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow != null)
            {
                var categoria = dgvCategorias.CurrentRow.DataBoundItem as Categoria;
                if (categoria != null)
                {
                    txtNombreCategoria.Text = categoria.Nombre;
                }

            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            _formAnterior.Show();
            this.Close();
        }
    }
}
