using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace CommonAppHostLib
{
    public class CommonMvcAppStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            SetupWebSecurity(services);
            services.AddMvcCore((MvcOptions options) => { });
        }

        public void Configure(IApplicationBuilder app)
        {
            app.UseMvcWithDefaultRoute();
        }

        public static void SetupWebSecurity(IServiceCollection services)
        {
            services.AddAuthenticationCore();
            services.AddAuthorization();
        }

    }
}
