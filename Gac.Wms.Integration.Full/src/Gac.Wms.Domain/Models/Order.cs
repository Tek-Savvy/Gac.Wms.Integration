
using System.ComponentModel.DataAnnotations;

namespace Gac.Wms.Domain.Models
{
    public enum OrderType { PurchaseOrder, SalesOrder }

    public class Order
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string OrderId { get; set; } = null!;

        public OrderType Type { get; set; }

        public DateTime ProcessingDate { get; set; }

        [MaxLength(100)]
        public string? CustomerIdentifier { get; set; }

        [MaxLength(500)]
        public string? ShipmentAddress { get; set; }

        public List<OrderItem> Items { get; set; } = new();
    }
}
