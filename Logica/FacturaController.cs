using Modelo;
using Modelo.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class FacturaController
    {
        private BaseDatos bd;

        public FacturaController()
        {
            bd = new BaseDatos();
        }

        public int CrearFactura(int idVentas)
        {
            return bd.GuardarFactura(idVentas);
        }

        public List<FacturaEntity> ObtenerFacturas()
        {
            return bd.TraerFacturas();
        }

        public DataTable ObtenerFacturaCompleta(int idVenta)
        {
                return bd.TraerFacturaCompletaPorVenta(idVenta);
        }

        public int EliminarFacturaPorVenta(int idVenta)
        {
            return bd.EliminarFacturaPorVenta(idVenta);
        }


    }
}