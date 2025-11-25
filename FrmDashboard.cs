namespace HojadeTrabajo
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
        }
    
    private void FrmDashboard_Load(object sender, EventArgs e)
        {
            var inv = Program.Inventario;

            lblTotalCategorias.Text = inv.ObtenerTotalCategorias().ToString();
            lblTotalProductos.Text = inv.ObtenerTotalProductos().ToString();
            lblValorInventario.Text = $"Q {inv.ObtenerValorTotalInventario():N2}";

            var mayor = inv.ObtenerProductoConMayorStock();
            lblMayorStock.Text = mayor != null
                ? $"{mayor.Nombre} ({mayor.Stock} unidades)"
                : "N/A";

        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            var frm = new FrmCategorias(this);
            this.Hide();
            frm.Show();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            var frm = new FrmProductos(this);
            this.Hide();
            frm.Show(); 
        }

        private void btnMovimientos_Click(object sender, EventArgs e)
        {
            var frm = new FrmMovimientos(this);
            this.Hide();
            frm.Show();
        }

    }
}
