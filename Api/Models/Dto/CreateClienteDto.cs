using System.ComponentModel.DataAnnotations;

namespace Api.Models
{
    public class CreateClienteDto
    {
        
        [MaxLength(30)]
        public string? Nombre { get; set; }

        [MaxLength(30)]
        public string? Apellido { get; set; }

        [MaxLength(20)]
        [RegularExpression("^(RUC|CI)$", ErrorMessage = "El tipo de documento debe ser 'RUC' o 'CI'.")]
        public string? TipoDocumento { get; set; }

        [MaxLength(30)]
        public string? Documento { get; set; }
    }
}
