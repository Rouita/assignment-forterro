using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductInventory.Infrastructure.Logging
{
    public class AppLogger : IAppLogger
    {
        public AppLogger()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(
                    path: "logs/inventory.log",
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
                )
                .CreateLogger();
        }

        public void LogInfo(string message) => Log.Information(message);
        public void LogWarning(string message) => Log.Warning(message);
        public void LogError(string message, Exception? ex = null) => Log.Error(ex, message);
    }
}
