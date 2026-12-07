using System.ComponentModel.DataAnnotations;

namespace T2_DSW.Models
{
    public class Operacion
    {
        public int IdOperacion { get; set; }

        [Required(ErrorMessage = "El código de operación es obligatorio")]
        public string CodigoOperacion { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria")]
        public string Descripcion { get; set; } = string.Empty;

        public int? IdCliente { get; set; }
        public string? RazonSocialCliente { get; set; }
        public string Estado { get; set; } = "Activa";
    }
}
