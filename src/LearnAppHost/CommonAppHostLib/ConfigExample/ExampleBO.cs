using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CommonAppHostLib.ConfigExample
{
    public class ExampleBO
    {
        MyAppConfig _config;
        ILogger<ExampleBO> _logger;

        public ExampleBO(IOptions<MyAppConfig> config, 
            IOptionsSnapshot<MyAppConfig> config2,
            IOptionsMonitor<MyAppConfig> config3,
            ILogger<ExampleBO> logger)
        {
            this._config = config.Value;
            this._logger = logger;
        }
    }
}
