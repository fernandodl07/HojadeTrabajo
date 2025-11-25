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
    public partial class FrmProductos : Form
    {
        private Form _formAnterior;
        public FrmProductos(Form formAnterior)
        {
            InitializeComponent();
            _formAnterior = formAnterior;
            this.Load += FrmProductos_Load;
        }
        private void FrmProductos_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            CargarProductos();

        }
        private void LimpiarFormulario()
        {
            txtNombreProducto.Clear();
            txtPrecio.Clear();
            txtCantidadInicial.Text = "0";

            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;
        }

        private void CargarCategorias()
        {
            var categorias = Program.Inventario.ObtenerCategorias();

            if (categorias.Count == 0)
            {
                MessageBox.Show("Primero debe crear categorías en el formulario de Categorías.");
                return;
            }

            cmbCategoria.DataSource = categorias;
            cmbCategoria.DisplayMember = "Nombre";
            cmbCategoria.ValueMember = "Id";
        }


        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCategoria.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar una categoría.");
                    return;
                }

                string nombre = txtNombreProducto.Text;
                var categoria = (Categoria)cmbCategoria.SelectedItem;

                // --- leer precio desde TextBox ---
                decimal precio;
                if (!decimal.TryParse(txtPrecio.Text, out precio) || precio <= 0)
                {
                    MessageBox.Show("Ingrese un precio válido mayor que 0.");
                    return;
                }

                // --- leer cantidad inicial desde TextBox ---
                int cantidadInicial;
                if (!int.TryParse(txtCantidadInicial.Text, out cantidadInicial) || cantidadInicial < 0)
                {
                    MessageBox.Show("Ingrese una cantidad inicial válida (0 o mayor).");
                    return;
                }

                Program.Inventario.CrearProducto(nombre, categoria.Id, precio, cantidadInicial);

                MessageBox.Show("Producto creado correctamente.");
                LimpiarFormulario();
                CargarProductos();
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
                if (dgvProductos.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un producto de la lista.");
                    return;
                }

                var producto = dgvProductos.CurrentRow.DataBoundItem as Producto;
                if (producto == null)
                    return;

                if (cmbCategoria.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar una categoría.");
                    return;
                }

                string nuevoNombre = txtNombreProducto.Text;
                var categoria = (Categoria)cmbCategoria.SelectedItem;

                decimal nuevoPrecio;
                if (!decimal.TryParse(txtPrecio.Text, out nuevoPrecio) || nuevoPrecio <= 0)
                {
                    MessageBox.Show("Ingrese un precio válido mayor que 0.");
                    return;
                }

                Program.Inventario.EditarProducto(producto.Id, nuevoNombre, categoria.Id, nuevoPrecio);

                MessageBox.Show("Producto actualizado correctamente.");
                CargarProductos();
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
                if (dgvProductos.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un producto de la lista.");
                    return;
                }

                var producto = dgvProductos.CurrentRow.DataBoundItem as Producto;
                if (producto == null)
                    return;

                var confirm = MessageBox.Show(
                    $"¿Seguro que desea eliminar el producto '{producto.Nombre}'?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    Program.Inventario.EliminarProducto(producto.Id);
                    MessageBox.Show("Producto eliminado correctamente.");
                    LimpiarFormulario();
                    CargarProductos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            _formAnterior.Show();
            this.Close();
        }

        private void CargarProductos()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = Program.Inventario.ObtenerProductos();

            if (dgvProductos.Columns.Count > 0)
            {
                dgvProductos.Columns["Id"].HeaderText = "ID";
                dgvProductos.Columns["Nombre"].HeaderText = "Producto";
                dgvProductos.Columns["Categoria"].HeaderText = "Categoría";
                dgvProductos.Columns["PrecioUnitario"].HeaderText = "Precio";
                dgvProductos.Columns["Stock"].HeaderText = "Stock";
            }

        }

        private void dgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
                return;

            var producto = dgvProductos.CurrentRow.DataBoundItem as Producto;
            if (producto == null)
                return;

            txtNombreProducto.Text = producto.Nombre;
            txtPrecio.Text = producto.PrecioUnitario.ToString("0.00");

            if (producto.Categoria != null)
            {
                cmbCategoria.SelectedItem = producto.Categoria;
            }

            txtCantidadInicial.Text = "0";


        }
    }
}
