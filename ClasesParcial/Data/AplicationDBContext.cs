using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using ClasesParcial;
using ClasesParcial.Modelo;


namespace ClasesParcial.Data
{
    public class AplicationDBContext : DbContext
    {
        public DbSet<Producto> producto { get; set; }
        public DbSet<Ventas> ventas { get; set; }
        public DbSet<Cliente> cliente { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=LocalHost;Database=Prueba2;Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}
