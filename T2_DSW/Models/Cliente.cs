using System.ComponentModel.DataAnnotations;

namespace T2_DSW.Models
{
    public class Cliente
    {
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El RUC es obligatorio")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "El RUC debe tener 11 dígitos")]
        public string RUC { get; set; } = string.Empty;

        [Required(ErrorMessage = "La Razón Social es obligatoria")]
        public string RazonSocial { get; set; } = string.Empty;

        [Required(ErrorMessage = "El Contacto es obligatorio")]
        public string Contacto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El Correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El Teléfono es obligatorio")]
        public string Telefono { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }
}
