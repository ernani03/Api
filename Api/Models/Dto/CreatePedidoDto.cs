using System.ComponentModel.DataAnnotations;

namespace Api.Models
{
    public class CreatePedidoDto
    {
        public int ID { get; set; }

        public int IdCliente { get; set; }

        public int Total { get; set; }
        public string? Cliente { get; set; }
    }
}
