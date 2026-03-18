using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Logica;
using Modelo.Entities;

namespace Principal
{
    public partial class VerVentas : Form
    {
        private VentasController ventasController;

        public VerVentas()
        {
            InitializeComponent();
            ventasController = new VentasController();

            this.Load += VerVentas_Load;
        }

        private void VerVentas_Load(object sender, EventArgs e)
        {
            CargarVentas();
        }

        // ==============================
        // 1) CARGAR VENTAS
        // ==============================
        private void CargarVentas()
        {
            try
            {
                List<VentasEntity> ventas = ventasController.ObtenerVentas();

                DataTable dt = new DataTable();
                dt.Columns.Add("id_ventas", typeof(int));
                dt.Columns.Add("usuario", typeof(string));
                dt.Columns.Add("fecha", typeof(DateTime));
                dt.Columns.Add("total", typeof(decimal));

                foreach (var venta in ventas)
                {
                    dt.Rows.Add(venta.Id_ventas, venta.usuario.nombre, venta.fecha, venta.total);
                }

                dgvVentas.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las ventas: " + ex.Message);
            }
        }

        // ==============================
        // 2) CUANDO SELECCIONA UNA VENTA
        // ==============================
        private void dgvVentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int idVenta = Convert.ToInt32(dgvVentas.Rows[e.RowIndex].Cells["id_ventas"].Value);
                CargarDetallesVenta(idVenta);
            }
        }

        private void btnVerDetalles_Click(object sender, EventArgs e)
        {
            if (dgvVentas.SelectedRows.Count > 0)
            {
                int idVenta = Convert.ToInt32(dgvVentas.SelectedRows[0].Cells["id_ventas"].Value);
                CargarDetallesVenta(idVenta);
            }
            else
            {
                MessageBox.Show("Selecciona una venta para ver los detalles.");
            }
        }

        // ==============================
        // 3) CARGAR DETALLES DE LA VENTA
        // ==============================
        private void CargarDetallesVenta(int idVenta)
        {
            try
            {
                DetalleVentasController detalleVentas = new DetalleVentasController();
                var detalles = detalleVentas.TraerDetalles(idVenta);

                DataTable dt = new DataTable();
                dt.Columns.Add("id_detalle_venta", typeof(int));
                dt.Columns.Add("id_producto", typeof(int));
                dt.Columns.Add("cantidad", typeof(int));
                dt.Columns.Add("subtotal", typeof(decimal));

                foreach (var detalle in detalles)
                {
                    dt.Rows.Add(detalle.Id_detalle_venta, detalle.Id_producto, detalle.cantidad, detalle.subtotal);
                }

                dgvDetallesVenta.DataSource = dt;

                // OCULTAR ID DEL DETALLE (pero se usa para actualizar)
                dgvDetallesVenta.Columns["id_detalle_venta"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar detalles de venta: " + ex.Message);
            }
        }

        // ==============================
        // 4) ELIMINAR VENTA
        // ==============================
        private void btnEliminarVenta_Click(object sender, EventArgs e)
        {
            if (dgvVentas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una venta para eliminar.");
                return;
            }

            int idVenta = Convert.ToInt32(dgvVentas.SelectedRows[0].Cells["id_ventas"].Value);

            DialogResult resultado = MessageBox.Show(
                "¿Deseas eliminar esta venta?",
                "Confirmación",
                MessageBoxButtons.YesNo
            );

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    // 1) Eliminar detalles primero
                    DetalleVentasController detalleController = new DetalleVentasController();
                    var detalles = detalleController.TraerDetalles(idVenta);

                    foreach (var detalle in detalles)
                    {
                        detalleController.EliminarDetalleVenta(detalle.Id_detalle_venta);
                    }

                    // 2) Eliminar factura (si existe)
                    FacturaController facturaController = new FacturaController();
                    facturaController.EliminarFacturaPorVenta(idVenta);

                    // 3) Eliminar venta
                    int filasAfectadas = ventasController.EliminarVenta(idVenta);

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Venta eliminada correctamente.");
                        CargarVentas();
                        dgvDetallesVenta.DataSource = null;
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar la venta.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar la venta: " + ex.Message);
                }

            }
        }

        // ==============================
        // 5) ACTUALIZAR VENTA Y DETALLES
        // ==============================
        private void btnActualizarVenta_Click(object sender, EventArgs e)
        {
            if (dgvVentas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una venta para actualizar.");
                return;
            }

            if (dgvDetallesVenta.Rows.Count == 0)
            {
                MessageBox.Show("Esta venta no tiene detalles cargados.");
                return;
            }

            int idVenta = Convert.ToInt32(dgvVentas.SelectedRows[0].Cells["id_ventas"].Value);
            DateTime nuevaFecha = dtpFechaVenta.Value;

            try
            {
                // 1) Calcular nuevo total sumando subtotales
                decimal nuevoTotal = 0;

                foreach (DataGridViewRow fila in dgvDetallesVenta.Rows)
                {
                    if (fila.IsNewRow) continue;

                    if (fila.Cells["subtotal"].Value != null)
                    {
                        decimal subtotal;
                        if (decimal.TryParse(fila.Cells["subtotal"].Value.ToString(), out subtotal))
                        {
                            nuevoTotal += subtotal;
                        }
                    }
                }

                // 2) Actualizar venta
                int filasAfectadas = ventasController.ActualizarVenta(idVenta, nuevaFecha, nuevoTotal);

                if (filasAfectadas <= 0)
                {
                    MessageBox.Show("No se pudo actualizar la venta.");
                    return;
                }

                // 3) Actualizar detalles
                DetalleVentasController detalleController = new DetalleVentasController();

                foreach (DataGridViewRow fila in dgvDetallesVenta.Rows)
                {
                    if (fila.IsNewRow) continue;

                    int idDetalleVenta = Convert.ToInt32(fila.Cells["id_detalle_venta"].Value);
                    int idProducto = Convert.ToInt32(fila.Cells["id_producto"].Value);
                    int cantidad = Convert.ToInt32(fila.Cells["cantidad"].Value);
                    decimal subtotal = Convert.ToDecimal(fila.Cells["subtotal"].Value);

                    detalleController.ActualizarDetalleVenta(idDetalleVenta, idProducto, cantidad, subtotal);
                }

                MessageBox.Show("Venta actualizada correctamente.");
                CargarVentas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar la venta: " + ex.Message);
            }
        }

        private void VerFactura_Click(object sender, EventArgs e)
        {
            if (dgvVentas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una venta para ver la factura.");
                return;
            }

            int idVenta = Convert.ToInt32(dgvVentas.SelectedRows[0].Cells["id_ventas"].Value);

            Factura factura = new Factura(idVenta);
            factura.ShowDialog();
        }
    }
}
