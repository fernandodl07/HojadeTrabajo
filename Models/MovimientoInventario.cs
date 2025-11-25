using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HojadeTrabajo.Models
{
    public enum TipoMovimiento
    {
        Entrada,
        Salida
    }

    public class MovimientoInventario
    {
        public int Id { get; set; }
        public Producto Producto { get; set; } = null!;
        public TipoMovimiento Tipo { get; set; }
        public int Cantidad { get; set; }
        public DateTime Fecha { get; set; }

        public MovimientoInventario(Producto producto, TipoMovimiento tipo, int cantidad)
        {
            Producto = producto;
            Tipo = tipo;
            Cantidad = cantidad;
            Fecha = DateTime.Now;
        }

    }
}
