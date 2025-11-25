namespace HojadeTrabajo
{
    partial class FrmDashboard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTotalProductos = new Label();
            lblTotalCategorias = new Label();
            lblValorInventario = new Label();
            lblMayorStock = new Label();
            btnCategorias = new Button();
            btnProductos = new Button();
            btnMovimientos = new Button();
            SuspendLayout();
            // 
            // lblTotalProductos
            // 
            lblTotalProductos.AutoSize = true;
            lblTotalProductos.Location = new Point(61, 108);
            lblTotalProductos.Name = "lblTotalProductos";
            lblTotalProductos.Size = new Size(90, 15);
            lblTotalProductos.TabIndex = 0;
            lblTotalProductos.Text = "Total Productos";
            // 
            // lblTotalCategorias
            // 
            lblTotalCategorias.AutoSize = true;
            lblTotalCategorias.Location = new Point(61, 143);
            lblTotalCategorias.Name = "lblTotalCategorias";
            lblTotalCategorias.Size = new Size(92, 15);
            lblTotalCategorias.TabIndex = 1;
            lblTotalCategorias.Text = "Total Categorias";
            // 
            // lblValorInventario
            // 
            lblValorInventario.AutoSize = true;
            lblValorInventario.Location = new Point(61, 185);
            lblValorInventario.Name = "lblValorInventario";
            lblValorInventario.Size = new Size(89, 15);
            lblValorInventario.TabIndex = 2;
            lblValorInventario.Text = "Valor Inventario";
            // 
            // lblMayorStock
            // 
            lblMayorStock.AutoSize = true;
            lblMayorStock.Location = new Point(61, 223);
            lblMayorStock.Name = "lblMayorStock";
            lblMayorStock.Size = new Size(125, 15);
            lblMayorStock.TabIndex = 3;
            lblMayorStock.Text = "Producto Mayor Stock";
            // 
            // btnCategorias
            // 
            btnCategorias.Location = new Point(564, 126);
            btnCategorias.Name = "btnCategorias";
            btnCategorias.Size = new Size(93, 23);
            btnCategorias.TabIndex = 4;
            btnCategorias.Text = "Categorias";
            btnCategorias.UseVisualStyleBackColor = true;
            btnCategorias.Click += btnCategorias_Click;
            // 
            // btnProductos
            // 
            btnProductos.Location = new Point(564, 168);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(93, 23);
            btnProductos.TabIndex = 5;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = true;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnMovimientos
            // 
            btnMovimientos.Location = new Point(564, 215);
            btnMovimientos.Name = "btnMovimientos";
            btnMovimientos.Size = new Size(93, 23);
            btnMovimientos.TabIndex = 6;
            btnMovimientos.Text = "Movimientos";
            btnMovimientos.UseVisualStyleBackColor = true;
            btnMovimientos.Click += btnMovimientos_Click;
            // 
            // FrmDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnMovimientos);
            Controls.Add(btnProductos);
            Controls.Add(btnCategorias);
            Controls.Add(lblMayorStock);
            Controls.Add(lblValorInventario);
            Controls.Add(lblTotalCategorias);
            Controls.Add(lblTotalProductos);
            Name = "FrmDashboard";
            Text = "Dashboard";
            Load += FrmDashboard_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTotalProductos;
        private Label lblTotalCategorias;
        private Label lblValorInventario;
        private Label lblMayorStock;
        private Button btnCategorias;
        private Button btnProductos;
        private Button btnMovimientos;
    }
}
