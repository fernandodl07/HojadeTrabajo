using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HojadeTrabajo.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public Categoria Categoria { get; set; } = null!;
        public decimal PrecioUnitario { get; set; }   // > 0
        public int Stock { get; private set; }        // NO editable directo

        public Producto(Categoria categoria, string nombre, decimal precio, int cantidadInicial)
        {
            Categoria = categoria;
            Nombre = nombre;
            PrecioUnitario = precio;
            Stock = cantidadInicial;
        }

        public void RegistrarEntrada(int cantidad)
        {
            if (cantidad <= 0)
                throw new InvalidOperationException("La cantidad de entrada debe ser mayor que cero.");

            Stock += cantidad;
        }

        public void RegistrarSalida(int cantidad)
        {
            if (cantidad <= 0)
                throw new InvalidOperationException("La cantidad de salida debe ser mayor que cero.");

            if (cantidad > Stock)
                throw new InvalidOperationException("No hay suficiente stock para realizar esta salida.");

            Stock -= cantidad;
        }

    }
}