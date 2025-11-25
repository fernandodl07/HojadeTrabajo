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
    public partial class FrmMovimientos : Form
    {
        private Form _formAnterior;
        public FrmMovimientos(Form formAnterior)
        {
            InitializeComponent();
            _formAnterior = formAnterior;
            this.Load += FrmMovimientos_Load;

        }

        private void FrmMovimientos_Load(object sender, EventArgs e)
        {
            CargarProductos();
            CargarMovimientos();
        }
        private void CargarProductos()
        {
            var productos = Program.Inventario.ObtenerProductos();

            if (productos.Count == 0)
            {
                MessageBox.Show("Primero debe crear productos en el formulario de Productos.");
                return;
            }

            cmbProducto.DataSource = productos;
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.ValueMember = "Id";
        }

        private void CargarMovimientos()
        {
            dgvMovimientos.DataSource = null;
            dgvMovimientos.DataSource = Program.Inventario.ObtenerMovimientos();

            if (dgvMovimientos.Columns.Count > 0)
            {
                dgvMovimientos.Columns["Id"].HeaderText = "ID";
                dgvMovimientos.Columns["Producto"].HeaderText = "Producto";
                dgvMovimientos.Columns["Tipo"].HeaderText = "Tipo";
                dgvMovimientos.Columns["Cantidad"].HeaderText = "Cantidad";
                dgvMovimientos.Columns["Fecha"].HeaderText = "Fecha";
            }

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbProducto.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione un producto.");
                    return;
                }

                int cantidad;
                if (!int.TryParse(txtCantidad.Text, out cantidad) || cantidad <= 0)
                {
                    MessageBox.Show("Ingrese una cantidad válida mayor que 0.");
                    return;
                }

                var producto = (Producto)cmbProducto.SelectedItem;

                if (rbEntrada.Checked)
                {
                    Program.Inventario.RegistrarEntrada(producto.Id, cantidad);
                }
                else if (rbSalida.Checked)
                {
                    Program.Inventario.RegistrarSalida(producto.Id, cantidad);
                }
                else
                {
                    MessageBox.Show("Seleccione si es Entrada o Salida.");
                    return;
                }

                MessageBox.Show("Movimiento registrado correctamente.");
                txtCantidad.Clear();
                CargarMovimientos();
            }
            catch (Exception ex)
            {
                // Aquí te puede decir "No hay suficiente stock..." si es salida grande
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            _formAnterior.Show();
            this.Close();
        }
    }
}
