using System.ComponentModel.DataAnnotations;

namespace Api.Models
{
    public class PedidoDetalleDto
    {
        public int IdPedido { get; set; }

        [Required]
        public int IdProducto { get; set; }

        [Required]
        public int Cantidad { get; set; }

        public int? Precio { get; set; }
    }
}
