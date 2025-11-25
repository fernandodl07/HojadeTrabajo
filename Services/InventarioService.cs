using HojadeTrabajo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HojadeTrabajo.Services
{
    public class InventarioService
    {
        private readonly List<Categoria> _categorias = new List<Categoria>();
        private readonly List<Producto> _productos = new List<Producto>();
        private readonly List<MovimientoInventario> _movimientos = new List<MovimientoInventario>();

        private int _nextCategoriaId = 1;
        private int _nextProductoId = 1;
        private int _nextMovimientoId = 1;

        // --------- CATEGORÍAS ---------

        public List<Categoria> ObtenerCategorias()
        {
            return _categorias.ToList();
        }

        public Categoria CrearCategoria(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new InvalidOperationException("El nombre de la categoría no puede estar vacío.");

            if (_categorias.Any(c => c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Ya existe una categoría con ese nombre.");

            var categoria = new Categoria
            {
                Id = _nextCategoriaId++,
                Nombre = nombre.Trim()
            };

            _categorias.Add(categoria);
            return categoria;
        }

        public void EditarCategoria(int id, string nuevoNombre)
        {
            var categoria = _categorias.FirstOrDefault(c => c.Id == id)
                            ?? throw new InvalidOperationException("Categoría no encontrada.");

            if (string.IsNullOrWhiteSpace(nuevoNombre))
                throw new InvalidOperationException("El nombre de la categoría no puede estar vacío.");

            categoria.Nombre = nuevoNombre.Trim();
        }

        public void EliminarCategoria(int id)
        {
            var categoria = _categorias.FirstOrDefault(c => c.Id == id)
                            ?? throw new InvalidOperationException("Categoría no encontrada.");

            bool tieneProductos = _productos.Any(p => p.Categoria.Id == id);
            if (tieneProductos)
                throw new InvalidOperationException("No se puede eliminar la categoría porque tiene productos asociados.");

            _categorias.Remove(categoria);
        }

        // --------- PRODUCTOS ---------

        public List<Producto> ObtenerProductos()
        {
            return _productos.ToList();
        }

        public Producto CrearProducto(string nombre, int categoriaId, decimal precioUnitario, int cantidadInicial)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new InvalidOperationException("El nombre del producto no puede estar vacío.");

            var categoria = _categorias.FirstOrDefault(c => c.Id == categoriaId)
                            ?? throw new InvalidOperationException("Debe seleccionar una categoría válida.");

            if (precioUnitario <= 0)
                throw new InvalidOperationException("El precio unitario debe ser mayor que cero.");

            if (cantidadInicial < 0)
                throw new InvalidOperationException("La cantidad inicial no puede ser negativa.");

            var producto = new Producto(categoria, nombre.Trim(), precioUnitario, cantidadInicial)
            {
                Id = _nextProductoId++
            };

            _productos.Add(producto);

            // Se registra movimientos de entrada inicial (si hay stock)
            if (cantidadInicial > 0)
            {
                var mov = new MovimientoInventario(producto, TipoMovimiento.Entrada, cantidadInicial)
                {
                    Id = _nextMovimientoId++
                };
                _movimientos.Add(mov);
            }

            return producto;
        }

        public void EditarProducto(int id, string nuevoNombre, int nuevaCategoriaId, decimal nuevoPrecio)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id)
                           ?? throw new InvalidOperationException("Producto no encontrado.");

            if (string.IsNullOrWhiteSpace(nuevoNombre))
                throw new InvalidOperationException("El nombre del producto no puede estar vacío.");

            var categoria = _categorias.FirstOrDefault(c => c.Id == nuevaCategoriaId)
                            ?? throw new InvalidOperationException("Debe seleccionar una categoría válida.");

            if (nuevoPrecio <= 0)
                throw new InvalidOperationException("El precio debe ser mayor que cero.");

            producto.Nombre = nuevoNombre.Trim();
            producto.Categoria = categoria;
            producto.PrecioUnitario = nuevoPrecio;
            // OJO: Stock NO se toca aquí (solo con movimientos)
        }

        public void EliminarProducto(int id)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id)
                           ?? throw new InvalidOperationException("Producto no encontrado.");

            _productos.Remove(producto);

            // Opcional:  Remover movimientos
            _movimientos.RemoveAll(m => m.Producto.Id == id);
        }

        // --------- MOVIMIENTOS ---------

        public List<MovimientoInventario> ObtenerMovimientos()
        {
            return _movimientos
                .OrderByDescending(m => m.Fecha)
                .ToList();
        }

        public List<MovimientoInventario> ObtenerMovimientosPorProducto(int productoId)
        {
            return _movimientos
                .Where(m => m.Producto.Id == productoId)
                .OrderByDescending(m => m.Fecha)
                .ToList();
        }

        public void RegistrarEntrada(int productoId, int cantidad)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == productoId)
                           ?? throw new InvalidOperationException("Producto no encontrado.");

            producto.RegistrarEntrada(cantidad);

            var mov = new MovimientoInventario(producto, TipoMovimiento.Entrada, cantidad)
            {
                Id = _nextMovimientoId++
            };
            _movimientos.Add(mov);
        }

        public void RegistrarSalida(int productoId, int cantidad)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == productoId)
                           ?? throw new InvalidOperationException("Producto no encontrado.");

            producto.RegistrarSalida(cantidad); // aquí se valida stock suficiente

            var mov = new MovimientoInventario(producto, TipoMovimiento.Salida, cantidad)
            {
                Id = _nextMovimientoId++
            };
            _movimientos.Add(mov);
        }

        // --------- DASHBOARD / KPIs ---------

        public int ObtenerTotalProductos()
        {
            return _productos.Count;
        }

        public int ObtenerTotalCategorias()
        {
            return _categorias.Count;
        }

        public decimal ObtenerValorTotalInventario()
        {
            return _productos.Sum(p => p.PrecioUnitario * p.Stock);
        }

        public Producto? ObtenerProductoConMayorStock()
        {
            if (_productos.Count == 0)
                return null;

            return _productos
                .OrderByDescending(p => p.Stock)
                .FirstOrDefault();
        }

    }
}
