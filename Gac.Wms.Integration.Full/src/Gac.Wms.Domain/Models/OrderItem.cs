
using System.ComponentModel.DataAnnotations;

namespace Gac.Wms.Domain.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string ProductCode { get; set; } = null!;

        public int Quantity { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }
    }
}
