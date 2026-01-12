using CommonAppHostLib;
using Microsoft.AspNetCore.Mvc;

namespace WebApp
{
    public class MvcAppStartup
    {
        IConfiguration _config;

        public MvcAppStartup(IConfiguration config)
        {
            this._config = config;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            CommonMvcAppStartup.SetupServices(services);

            services.AddMvcCore((MvcOptions options) =>
            {
                // Only available for newer library version in .NET
                // Not .NET Framework 4.8
                options.EnableEndpointRouting = false;
                CommonMvcAppStartup.ConfigureMvcOptions(options);
            });

        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            CommonMvcAppStartup.SetupAppBuilder(app);
        }
    }
}
