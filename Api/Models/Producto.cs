using System.ComponentModel.DataAnnotations;

namespace Api.Models
{
    public class Producto
    {
        public int ID { get; set; }

        [MaxLength(10)]
        public string? Codigo { get; set; }

        [MaxLength(30)]
        public string? Descripcion { get; set; }

        [MaxLength(10)]
        public string? UnidadMedida { get; set; }

        public int? Precio { get; set; }
    }
}
