using Azure.Core.Extensions;
using Serilog;

namespace AssetManagement.API.Extensions
{
    public static class LogExtension
    {
        public static void AddSerilog(this WebApplicationBuilder builder)
        {
            //Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(builder.Configuration).CreateLogger();

            //ILoggerFactory loggerFactory = LoggerFactory.Create(factoryBuilder =>
            //{
            //    factoryBuilder.Services.AddLogging(lb =>
            //    {
            //        lb.AddSerilog(Log.Logger, true);
            //    });
            //});

            //ILogger<Program> logger = loggerFactory.CreateLogger<Program>();
            //builder.Services.AddSingleton(typeof(Microsoft.Extensions.Logging.ILogger), logger);
        }
    }
}
