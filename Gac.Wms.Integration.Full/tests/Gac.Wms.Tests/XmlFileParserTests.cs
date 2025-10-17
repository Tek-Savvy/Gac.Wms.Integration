
using Xunit;
using Gac.Wms.Infrastructure.Services;

namespace Gac.Wms.Tests
{
    public class XmlFileParserTests
    {
        [Fact]
        public async void ParseOrderFromXmlAsync_ParsesSimpleXml()
        {
            var xml = @"<Order>
                <OrderId>ORD-123</OrderId>
                <OrderType>PO</OrderType>
                <ProcessingDate>2025-10-01T10:00:00Z</ProcessingDate>
                <Customer>
                    <Identifier>CUST-1</Identifier>
                </Customer>
                <Items>
                    <Item><ProductCode>P-1</ProductCode><Quantity>2</Quantity></Item>
                    <Item><ProductCode>P-2</ProductCode><Quantity>5</Quantity></Item>
                </Items>
            </Order>";

            var parser = new XmlFileParser();
            var dto = await parser.ParseOrderFromXmlAsync(xml);

            Assert.NotNull(dto);
            Assert.Equal("ORD-123", dto!.OrderId);
            Assert.Equal("PO", dto.Type);
            Assert.Equal("CUST-1", dto.CustomerIdentifier);
            Assert.Equal(2, dto.Items.Count);
            Assert.Equal("P-1", dto.Items[0].ProductCode);
        }
    }
}
