using System;
using System.Data;
using System.Windows.Forms;
using Logica;

namespace Principal
{
    public partial class Factura : Form
    {
        private FacturaController facturaController;
        private int idVenta;

        public Factura(int idVenta)
        {
            InitializeComponent();
            facturaController = new FacturaController();
            this.idVenta = idVenta;

            ConfigurarDgv();
            CargarFactura();
        }

        private void ConfigurarDgv()
        {
            dgvFactura.AutoGenerateColumns = true;
            dgvFactura.ReadOnly = true;
            dgvFactura.AllowUserToAddRows = false;
            dgvFactura.AllowUserToDeleteRows = false;
            dgvFactura.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void CargarFactura()
        {
            try
            {
                DataTable dt = facturaController.ObtenerFacturaCompleta(idVenta);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No se encontró información para esta venta.");
                    return;
                }

                // Campos de arriba
                txtNombre.Text = dt.Rows[0]["cliente"].ToString();
                dtpFecha.Value = Convert.ToDateTime(dt.Rows[0]["fechaVenta"]);
                txtTotal.Text = Convert.ToDecimal(dt.Rows[0]["totalVenta"]).ToString("0.00");

                // Tabla detalle
                DataTable dtDetalle = new DataTable();
                dtDetalle.Columns.Add("Producto");
                dtDetalle.Columns.Add("Precio");
                dtDetalle.Columns.Add("Cantidad");
                dtDetalle.Columns.Add("Subtotal");

                foreach (DataRow row in dt.Rows)
                {
                    dtDetalle.Rows.Add(
                        row["producto"].ToString(),
                        Convert.ToDecimal(row["precio"]).ToString("0.00"),
                        row["cantidad"].ToString(),
                        Convert.ToDecimal(row["subtotal"]).ToString("0.00")
                    );
                }

                dgvFactura.DataSource = dtDetalle;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar factura: " + ex.Message);
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            CargarFactura();
        }
    }
}
