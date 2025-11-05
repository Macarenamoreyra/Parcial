using System;
using System.Globalization;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ClasesParcial.Data;
using ClasesParcial.Modelo;


Console.WriteLine("Bienvenidos a la Tienda");
var exit = false;

while (!exit)
{
    Console.WriteLine();
    Console.WriteLine("1) Registrar producto");
    Console.WriteLine("2) Registrar cliente");
    Console.WriteLine("3) Registrar venta");
    Console.WriteLine("4) Reporte de ventas por cliente");
    Console.WriteLine("5) Listar productos");
    Console.WriteLine("6) Listar clientes");
    Console.WriteLine("0) Salir");
    Console.Write("Elige una opción: ");
    var key = Console.ReadLine()?.Trim();

    switch (key)
    {
        case "1":
            RegistrarProducto();
            break;
        case "2":
            RegistrarCliente();
            break;
        case "3":
            RegistrarVenta();
            break;
        case "4":
            ReporteVentasPorCliente();
            break;
        case "5":
            ListarProductos();
            break;
        case "6":
            ListarClientes();
            break;
        case "0":
            exit = true;
            break;
        default:
            Console.WriteLine("Opción no válida.");
            break;

    }
    static void RegistrarProducto()
    {
        using var context = new AplicationDBContext();
        Console.WriteLine("Ingrese Nombre Del Producto ");
        string nombre = Console.ReadLine();
        Console.WriteLine("Ingrese precio Del producto ");
        double precio = double.Parse(Console.ReadLine());

        var Producto = new Producto
        {
            Nombre = nombre,
            Precio = precio,
        };
        context.producto.Add(Producto);
        context.SaveChanges();

        Console.WriteLine(" Producto registrado correctamente.");

    }
    static void RegistrarCliente()
    {
        using var context = new AplicationDBContext();
        Console.WriteLine("Ingrese Nombre Del Cliente ");
        string nombre = Console.ReadLine();
        Console.WriteLine("Ingrese Direccion Del Cliente ");
        string direccion = Console.ReadLine();

        var Cliente = new Cliente
        {
            Nombre = nombre,
            Direccion = direccion,
        };
        context.cliente.Add(Cliente);
        context.SaveChanges();
        Console.WriteLine(" Cliente registrado correctamente.");
    }
    static void RegistrarVenta()
    {
        using var context = new AplicationDBContext();
        Console.WriteLine("Ingrese Id Del Cliente ");
        int clienteId = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese Id Del Producto ");
        int productoId = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese Cantidad ");
        int cantidad = int.Parse(Console.ReadLine());

        var Venta = new Ventas
        {
            ClienteId = clienteId,
            ProductoId = productoId,
            Cantidad = cantidad,
        };
        context.ventas.Add(Venta);
        context.SaveChanges();
        Console.WriteLine(" Venta registrada correctamente.");
    }
    static void ReporteVentasPorCliente()
    {
        using var context = new AplicationDBContext();
        var reporte = context.ventas
            .Include(v => v.Cliente)
            .Include(v => v.Producto)
            .GroupBy(v => v.Cliente.Nombre)
            .Select(g => new
            {
                Cliente = g.Key,
                TotalVentas = g.Sum(v => v.Cantidad * v.Producto.Precio)
            })
            .ToList();
        Console.WriteLine("Reporte de Ventas por Cliente:");
        foreach (var item in reporte)
        {
            Console.WriteLine($"Cliente: {item.Cliente}, Total Ventas: {item.TotalVentas:C}");
        }
    }
    static void ListarProductos()
    {
        using var context = new AplicationDBContext();
        var productos = context.producto.ToList();
        Console.WriteLine("Lista de Productos:");
        foreach (var producto in productos)
        {
            Console.WriteLine($"ID: {producto.IdProducto}, Nombre: {producto.Nombre}, Precio: {producto.Precio:C}");
        }
    }
    static void ListarClientes()
    {
        using var context = new AplicationDBContext();
        var clientes = context.cliente.ToList();
        Console.WriteLine("Lista de Clientes:");
        foreach (var cliente in clientes)
        {
            Console.WriteLine($"ID: {cliente.IdCliente}, Nombre: {cliente.Nombre}, Dirección: {cliente.Direccion}");
        }
    }
}
