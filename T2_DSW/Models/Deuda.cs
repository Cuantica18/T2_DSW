using System.ComponentModel.DataAnnotations;

namespace T2_DSW.Models
{
    public class Deuda
    {
        public int IdDeuda { get; set; }
        public int IdOperacion { get; set; }
        public string? CodigoOperacion { get; set; }
        public int IdConcepto { get; set; }
        public string? NombreConcepto { get; set; }

        [Required(ErrorMessage = "El periodo es obligatorio")]
        public string Periodo { get; set; } = string.Empty;

        [Range(0.01, 999999.99, ErrorMessage = "El monto debe ser mayor a 0")]
        public decimal Monto { get; set; }

        public DateTime FechaEmision { get; set; }
        public string Estado { get; set; } = "Pendiente";
    }
}
