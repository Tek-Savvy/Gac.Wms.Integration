
using Quartz;
using Gac.Wms.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Gac.Wms.Api.Jobs
{
    public class FilePollingJob : IJob
    {
        private readonly ILogger<FilePollingJob> _logger;
        private readonly IConfiguration _config;
        private readonly IFileParser _parser;
        private readonly IWmsClient _wmsClient;

        public FilePollingJob(ILogger<FilePollingJob> logger, IConfiguration config, IFileParser parser, IWmsClient wmsClient)
        {
            _logger = logger;
            _config = config;
            _parser = parser;
            _wmsClient = wmsClient;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            var folder = _config.GetValue<string>("FilePolling:PollingFolder") ?? "./incoming";
            _logger.LogInformation("FilePollingJob scanning folder {folder}", folder);

            if (!Directory.Exists(folder))
            {
                _logger.LogWarning("Polling folder does not exist: {folder}", folder);
                return;
            }

            var files = Directory.GetFiles(folder, "*.xml");
            foreach (var f in files)
            {
                try
                {
                    var content = await File.ReadAllTextAsync(f);
                    var orderDto = await _parser.ParseOrderFromXmlAsync(content);
                    if (orderDto != null)
                    {
                        var response = await _wmsClient.PushOrderAsync(orderDto);
                        if (response.IsSuccessStatusCode)
                        {
                            _logger.LogInformation("Pushed order {orderId} successfully. Deleting file {file}", orderDto.OrderId, f);
                            File.Delete(f);
                        }
                        else
                        {
                            _logger.LogWarning("Failed to push order {orderId}. Status {status}. File kept for retry.", orderDto.OrderId, response.StatusCode);
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Parser returned null for file {file}. moving to .invalid", f);
                        File.Move(f, f + ".invalid", true);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing file {file}", f);
                }
            }
        }
    }
}
