using System.ComponentModel.DataAnnotations;

namespace Api.Models
{
    public class Cliente
    {
        public int ID { get; set; }
        
        [MaxLength(30)]
        public string? Nombre { get; set; }

        [MaxLength(30)]
        public string? Apellido { get; set; }

        [MaxLength(20)]
        public string? TipoDocumento { get; set; }

        [MaxLength(30)]
        public string? Documento { get; set; }
    }
}
