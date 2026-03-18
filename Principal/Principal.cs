using System;
using System.Windows.Forms;

namespace Principal
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();

            ConfigurarMenuPorRol();
            ConfigurarBotonesSesion();
        }

        private void ConfigurarMenuPorRol()
        {
            // Si no hay sesión iniciada
            if (Session.UserId == 0 || Session.RoleId == 0)
            {
                usuariosToolStripMenuItem.Enabled = false;
                proveedoresToolStripMenuItem.Enabled = false;
                productosToolStripMenuItem.Enabled = false;
                ventasToolStripMenuItem.Enabled = false;

                registrarVentaToolStripMenuItem.Enabled = false;
                verVentasToolStripMenuItem.Enabled = false;

                return;
            }

            // Desactiva todo primero
            usuariosToolStripMenuItem.Enabled = false;
            proveedoresToolStripMenuItem.Enabled = false;
            productosToolStripMenuItem.Enabled = false;
            ventasToolStripMenuItem.Enabled = false;

            registrarVentaToolStripMenuItem.Enabled = false;
            verVentasToolStripMenuItem.Enabled = false;

            // Activar según rol
            switch (Session.RoleId)
            {
                case 1: // Cliente
                    registrarVentaToolStripMenuItem.Enabled = true;
                    break;

                case 2: // Vendedor
                    productosToolStripMenuItem.Enabled = true;
                    registrarVentaToolStripMenuItem.Enabled = true;
                    verVentasToolStripMenuItem.Enabled = true;
                    break;

                case 3: // Administrador
                    usuariosToolStripMenuItem.Enabled = true;
                    proveedoresToolStripMenuItem.Enabled = true;
                    productosToolStripMenuItem.Enabled = true;
                    ventasToolStripMenuItem.Enabled = true;

                    registrarVentaToolStripMenuItem.Enabled = true;
                    verVentasToolStripMenuItem.Enabled = true;
                    break;
            }
        }

        private void ConfigurarBotonesSesion()
        {
            bool haySesion = (Session.UserId != 0 && Session.RoleId != 0);

            btnLogin.Visible = !haySesion;
            btnRegistrarse.Visible = !haySesion;

            // Mostrar compras SOLO si es Cliente o Admin
            btnCompras.Visible = haySesion && (Session.RoleId == 1 || Session.RoleId == 3);

            // Mostrar cerrar sesión si hay sesión
            btnCerrarSesion.Visible = haySesion;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            var result = loginForm.ShowDialog();

            if (result == DialogResult.OK)
            {
                ConfigurarMenuPorRol();
                ConfigurarBotonesSesion();
            }
        }

        private void btnRegistrarse_Click(object sender, EventArgs e)
        {
            RegistrarseForm registrarseForm = new RegistrarseForm();
            var result = registrarseForm.ShowDialog();

            if (result == DialogResult.OK)
            {
                ConfigurarMenuPorRol();
                ConfigurarBotonesSesion();
            }
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.UserId = 0;
            Session.RoleId = 0;

            MessageBox.Show("Sesión cerrada correctamente.");

            ConfigurarMenuPorRol();
            ConfigurarBotonesSesion();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            FormCompra formCompra = new FormCompra();
            formCompra.Show();
        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Rodando Store v1.0\nDesarrollado por Mariana Ocampo",
                "Acerca de",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void verUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new VerUsuarios().ShowDialog();
        }

        private void registrarUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AgregarUsuario().ShowDialog();
        }

        private void actualizarUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new ActualizarUsuario().ShowDialog();
        }

        private void verProveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new VerProveedor().ShowDialog();
        }

        private void agregarProveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AgregarProveedor().ShowDialog();
        }

        private void actualizarProveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new ActualizarProveedor().ShowDialog();
        }

        private void verProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new VerProductos().ShowDialog();
        }

        private void agregarProductosToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            new AgregarProducto().ShowDialog();
        }

        private void actualizarProductosToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            new ActualizarProducto().ShowDialog();
        }

        private void registrarVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new RegistrarVentas().ShowDialog();
        }

        private void verVentasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new VerVentas().ShowDialog();
        }
    }
}
