using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace CommonAppHostLib
{
    public class AppStartup
    {
        public void Configure(IApplicationBuilder app)
        {
            // assembly : Microsoft.AspNetCore.Http.Abstractions
            // class : Microsoft.AspNetCore.Builder.IApplicationBuilder
            IApplicationBuilder app2 = app;

            IServiceProvider provider = app.ApplicationServices;
            CommonSetup.SetupAppBuilder(app);
        }

        public void ConfigureServices(IServiceCollection services)
        {
            CommonSetup.SetupServiceCollection(services);
        }
    }
}
