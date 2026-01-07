using Microsoft.AspNetCore.Mvc;

namespace WebApp
{
    public class MvcAppStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddMvcCore((MvcOptions options) =>
            {
                options.EnableEndpointRouting = false;
            });
        }

        public void Configure(IApplicationBuilder app)
        {

        }
    }
}
