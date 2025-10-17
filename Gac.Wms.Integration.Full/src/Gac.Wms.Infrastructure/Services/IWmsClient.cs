
using Gac.Wms.Domain.DTOs;

namespace Gac.Wms.Infrastructure.Services
{
    public interface IWmsClient
    {
        Task<HttpResponseMessage> PushOrderAsync(OrderCreateDto orderDto, CancellationToken ct = default);
    }
}
