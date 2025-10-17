
using System.Xml.Linq;
using Gac.Wms.Domain.DTOs;

namespace Gac.Wms.Infrastructure.Services
{
    public class XmlFileParser : IFileParser
    {
        public Task<OrderCreateDto?> ParseOrderFromXmlAsync(string xmlContent)
        {
            var doc = XDocument.Parse(xmlContent);
            var root = doc.Root;
            if (root == null) return Task.FromResult<OrderCreateDto?>(null);

            var dto = new OrderCreateDto
            {
                OrderId = (string?)root.Element("OrderId") ?? Guid.NewGuid().ToString(),
                Type = (string?)root.Element("OrderType") ?? "PO",
                ProcessingDate = DateTime.TryParse((string?)root.Element("ProcessingDate"), out var dt) ? dt : DateTime.UtcNow,
                CustomerIdentifier = (string?)root.Element("Customer")?.Element("Identifier") ?? string.Empty,
                ShipmentAddress = (string?)root.Element("ShipmentAddress") ?? string.Empty,
                Items = root.Element("Items")?.Elements("Item")
                    .Select(i => new OrderItemDto
                    {
                        ProductCode = (string?)i.Element("ProductCode") ?? string.Empty,
                        Quantity = (int?)i.Element("Quantity") ?? 0
                    }).ToList() ?? new List<OrderItemDto>()
            };

            return Task.FromResult<OrderCreateDto?>(dto);
        }
    }
}
