using System.ComponentModel.DataAnnotations;

namespace ClasesParcial.Modelo
{
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }

        public string Nombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
    }
}
