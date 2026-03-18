namespace Principal
{
    partial class RegistrarVentas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            toolStrip1 = new ToolStrip();
            toolStripLabel1 = new ToolStripLabel();
            txtCantidad = new TextBox();
            label3 = new Label();
            btnAgregarDetalle = new Button();
            label4 = new Label();
            txtID = new TextBox();
            label7 = new Label();
            txtPrecio = new TextBox();
            dgvDetalle = new DataGridView();
            label2 = new Label();
            txtTotal = new TextBox();
            btnRegistrarVenta = new Button();
            cbxProducto = new ComboBox();
            label5 = new Label();
            IdProducto = new DataGridViewTextBoxColumn();
            Producto = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            Precio = new DataGridViewTextBoxColumn();
            Subtotal = new DataGridViewTextBoxColumn();
            toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(315, 65);
            label1.Name = "label1";
            label1.Size = new Size(253, 35);
            label1.TabIndex = 43;
            label1.Text = "Registrar Ventas";
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = Color.Navy;
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripLabel1 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(914, 42);
            toolStrip1.TabIndex = 42;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Font = new Font("Arial", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStripLabel1.ForeColor = SystemColors.Control;
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(318, 39);
            toolStripLabel1.Text = "RODANDO STORE";
            // 
            // txtCantidad
            // 
            txtCantidad.Font = new Font("Arial", 9.75F);
            txtCantidad.Location = new Point(201, 247);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(189, 26);
            txtCantidad.TabIndex = 80;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 10.8F);
            label3.Location = new Point(97, 248);
            label3.Name = "label3";
            label3.Size = new Size(82, 21);
            label3.TabIndex = 79;
            label3.Text = "Cantidad";
            // 
            // btnAgregarDetalle
            // 
            btnAgregarDetalle.BackColor = Color.Navy;
            btnAgregarDetalle.Font = new Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAgregarDetalle.ForeColor = SystemColors.ButtonFace;
            btnAgregarDetalle.Location = new Point(101, 315);
            btnAgregarDetalle.Name = "btnAgregarDetalle";
            btnAgregarDetalle.Size = new Size(166, 64);
            btnAgregarDetalle.TabIndex = 76;
            btnAgregarDetalle.Text = "Agregar Detalle";
            btnAgregarDetalle.UseVisualStyleBackColor = false;
            btnAgregarDetalle.Click += btnAgregarDetalle_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Arial", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(97, 173);
            label4.Name = "label4";
            label4.Size = new Size(27, 21);
            label4.TabIndex = 75;
            label4.Text = "ID";
            // 
            // txtID
            // 
            txtID.Font = new Font("Arial", 9.75F);
            txtID.Location = new Point(201, 169);
            txtID.Name = "txtID";
            txtID.Size = new Size(189, 26);
            txtID.TabIndex = 74;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(454, 177);
            label7.Name = "label7";
            label7.Size = new Size(61, 21);
            label7.TabIndex = 73;
            label7.Text = "Precio";
            // 
            // txtPrecio
            // 
            txtPrecio.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrecio.Location = new Point(555, 173);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(189, 26);
            txtPrecio.TabIndex = 72;
            // 
            // dgvDetalle
            // 
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalle.Columns.AddRange(new DataGridViewColumn[] { IdProducto, Producto, Cantidad, Precio, Subtotal });
            dgvDetalle.Location = new Point(101, 397);
            dgvDetalle.Margin = new Padding(3, 4, 3, 4);
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.RowHeadersWidth = 51;
            dgvDetalle.Size = new Size(645, 279);
            dgvDetalle.TabIndex = 81;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(101, 724);
            label2.Name = "label2";
            label2.Size = new Size(49, 21);
            label2.TabIndex = 83;
            label2.Text = "Total";
            // 
            // txtTotal
            // 
            txtTotal.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTotal.Location = new Point(201, 724);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(154, 26);
            txtTotal.TabIndex = 82;
            // 
            // btnRegistrarVenta
            // 
            btnRegistrarVenta.BackColor = Color.Navy;
            btnRegistrarVenta.Font = new Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegistrarVenta.ForeColor = SystemColors.ButtonFace;
            btnRegistrarVenta.Location = new Point(579, 705);
            btnRegistrarVenta.Name = "btnRegistrarVenta";
            btnRegistrarVenta.Size = new Size(166, 64);
            btnRegistrarVenta.TabIndex = 84;
            btnRegistrarVenta.Text = "Registrar Venta";
            btnRegistrarVenta.UseVisualStyleBackColor = false;
            btnRegistrarVenta.Click += btnRegistrarVenta_Click;
            // 
            // cbxProducto
            // 
            cbxProducto.FormattingEnabled = true;
            cbxProducto.Location = new Point(555, 248);
            cbxProducto.Margin = new Padding(3, 4, 3, 4);
            cbxProducto.Name = "cbxProducto";
            cbxProducto.Size = new Size(138, 28);
            cbxProducto.TabIndex = 85;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial", 10.8F);
            label5.Location = new Point(454, 256);
            label5.Name = "label5";
            label5.Size = new Size(82, 21);
            label5.TabIndex = 86;
            label5.Text = "Producto";
            // 
            // IdProducto
            // 
            IdProducto.HeaderText = "IdProducto";
            IdProducto.MinimumWidth = 6;
            IdProducto.Name = "IdProducto";
            IdProducto.Visible = false;
            IdProducto.Width = 125;
            // 
            // Producto
            // 
            Producto.HeaderText = "Producto";
            Producto.MinimumWidth = 6;
            Producto.Name = "Producto";
            Producto.Width = 125;
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.MinimumWidth = 6;
            Cantidad.Name = "Cantidad";
            Cantidad.Width = 125;
            // 
            // Precio
            // 
            Precio.HeaderText = "Precio";
            Precio.MinimumWidth = 6;
            Precio.Name = "Precio";
            Precio.Width = 125;
            // 
            // Subtotal
            // 
            Subtotal.HeaderText = "Subtotal";
            Subtotal.MinimumWidth = 6;
            Subtotal.Name = "Subtotal";
            Subtotal.Width = 125;
            // 
            // RegistrarVentas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 785);
            Controls.Add(label5);
            Controls.Add(cbxProducto);
            Controls.Add(btnRegistrarVenta);
            Controls.Add(label2);
            Controls.Add(txtTotal);
            Controls.Add(dgvDetalle);
            Controls.Add(txtCantidad);
            Controls.Add(label3);
            Controls.Add(btnAgregarDetalle);
            Controls.Add(label4);
            Controls.Add(txtID);
            Controls.Add(label7);
            Controls.Add(txtPrecio);
            Controls.Add(label1);
            Controls.Add(toolStrip1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "RegistrarVentas";
            Text = "RegistrarVentas";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ToolStrip toolStrip1;
        private ToolStripLabel toolStripLabel1;
        private Label label6;
        private DateTimePicker dtpFecha;
        private TextBox txtCantidad;
        private Label label3;
        private TextBox txtDireccion;
        private Label label2;
        private Button btnAgregarDetalle;
        private Label label4;
        private TextBox txtID;
        private Label label7;
        private TextBox txtPrecio;
        private DataGridView dgvDetalle;
        private TextBox txtTotal;
        private Button btnRegistrarVenta;
        private ComboBox cbxProducto;
        private Label label5;
        private DataGridViewTextBoxColumn IdProducto;
        private DataGridViewTextBoxColumn Producto;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn Precio;
        private DataGridViewTextBoxColumn Subtotal;
    }
}