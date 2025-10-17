
namespace Gac.Wms.Domain.DTOs
{
    public class OrderCreateDto
    {
        public string OrderId { get; set; } = string.Empty;
        public string Type { get; set; } = "PO"; // "PO" or "SO"
        public DateTime ProcessingDate { get; set; }
        public string CustomerIdentifier { get; set; } = string.Empty;
        public string ShipmentAddress { get; set; } = string.Empty;
        public List<OrderItemDto> Items { get; set; } = new();
    }
}
