
using System.ComponentModel.DataAnnotations;

namespace Gac.Wms.Domain.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string ProductCode { get; set; } = null!;

        [Required]
        [MaxLength(250)]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public decimal WeightKg { get; set; }
        public decimal LengthCm { get; set; }
        public decimal WidthCm { get; set; }
        public decimal HeightCm { get; set; }
    }
}
