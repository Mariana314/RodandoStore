using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Logica;
using Modelo.Entities;

namespace Principal
{
    public partial class RegistrarVentas : Form
    {
        List<DetalleVentaEntity> listaDetalleVenta = new List<DetalleVentaEntity>();

        public RegistrarVentas()
        {
            InitializeComponent();
            this.Load += RegistrarVentas_Load;
        }

        private void RegistrarVentas_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void CargarProductos()
        {
            try
            {
                ProductoController productoController = new ProductoController();
                List<ProductoEntity> productos = productoController.ObtenerProductos();

                cbxProducto.DataSource = productos;
                cbxProducto.DisplayMember = "nombre";
                cbxProducto.ValueMember = "Id_producto";
                cbxProducto.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }

        private void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (cbxProducto.SelectedItem == null || string.IsNullOrWhiteSpace(txtCantidad.Text))
            {
                MessageBox.Show("Selecciona un producto y escribe la cantidad.");
                return;
            }

            ProductoEntity productoSeleccionado = (ProductoEntity)cbxProducto.SelectedItem;

            int cantidad;
            if (!int.TryParse(txtCantidad.Text, out cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Cantidad inválida.");
                return;
            }

            // Calcular subtotal
            decimal subtotal = productoSeleccionado.precio * cantidad;

            // Crear el detalle y agregarlo a la lista
            DetalleVentaEntity detalle = new DetalleVentaEntity
            {
                Id_producto = productoSeleccionado.Id_producto,
                cantidad = cantidad,
                subtotal = subtotal,
                Producto = productoSeleccionado
            };

            listaDetalleVenta.Add(detalle);

            // Actualizar DataGridView
            dgvDetalle.Rows.Add(
                productoSeleccionado.Id_producto,
                productoSeleccionado.nombre,
                cantidad,
                productoSeleccionado.precio,
                subtotal
            );

            // Actualizar total
            decimal totalActual = string.IsNullOrEmpty(txtTotal.Text) ? 0 : decimal.Parse(txtTotal.Text);
            totalActual += subtotal;
            txtTotal.Text = totalActual.ToString("0.00");

            // Limpiar campos
            txtCantidad.Text = "";
            cbxProducto.SelectedIndex = -1;
        }

        private void btnRegistrarVenta_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.Rows.Count == 0)
            {
                MessageBox.Show("Debes agregar al menos un producto antes de registrar la venta.");
                return;
            }

            try
            {
                VentasController ventasController = new VentasController();

                // Calcular total de la venta
                decimal totalVenta = 0;
                foreach (DataGridViewRow fila in dgvDetalle.Rows)
                {
                    if (fila.IsNewRow) continue;
                    totalVenta += Convert.ToDecimal(fila.Cells["Subtotal"].Value);
                }

                // 1) Registrar la venta y obtener el ID generado
                int idVentaGenerado = ventasController.CrearVenta(Session.UserId, totalVenta);

                // 2) Registrar los detalles
                DetalleVentasController detalleController = new DetalleVentasController();

                foreach (DataGridViewRow fila in dgvDetalle.Rows)
                {
                    if (fila.IsNewRow) continue;

                    int idProducto = Convert.ToInt32(fila.Cells["IdProducto"].Value);
                    int cantidad = Convert.ToInt32(fila.Cells["Cantidad"].Value);
                    decimal subtotal = Convert.ToDecimal(fila.Cells["Subtotal"].Value);

                    detalleController.CrearDetalle(idVentaGenerado, idProducto, cantidad, subtotal);
                }

                // 3) Crear la factura (solo con idVenta)
                FacturaController facturaController = new FacturaController();
                facturaController.CrearFactura(idVentaGenerado);

                MessageBox.Show("¡Venta registrada exitosamente!");

                // 4) Abrir la factura automáticamente
                Factura formFactura = new Factura(idVentaGenerado);
                formFactura.ShowDialog();

                // Limpiar campos después de cerrar la factura
                dgvDetalle.Rows.Clear();
                txtTotal.Text = "0.00";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la venta: " + ex.Message);
            }
        }
    }
}
