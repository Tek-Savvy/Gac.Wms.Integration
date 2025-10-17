
using Gac.Wms.Domain.DTOs;

namespace Gac.Wms.Infrastructure.Services
{
    public interface IFileParser
    {
        Task<OrderCreateDto?> ParseOrderFromXmlAsync(string xmlContent);
    }
}
