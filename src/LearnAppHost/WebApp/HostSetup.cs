using Microsoft.AspNetCore.Server.Kestrel.Core;
using CommonAppHostLib;

namespace WebApp
{
    /// <summary>
    /// Host configuration only for the new .NET (not the Windows .NET Framework)
    /// </summary>
    public static class HostSetup
    {
        public static IHostBuilder ConfigureWebHostBuilder(IHostBuilder builder)
        {
            // assembly : Microsoft.AspNetCore
            // class : Microsoft.Extensions.Hosting.GenericHostBuilderExtensions
            var b = builder
                .ConfigureWebHostDefaults(
                    (IWebHostBuilder configure) => ConfigureWebHostBuilder(configure),
                    (WebHostBuilderOptions configureOptions) => ConfigureWebHostOptions(configureOptions!)
                );
            return b;
        }

        public static IWebHostBuilder ConfigureWebHostBuilder(IWebHostBuilder builder)
        {
            // assembly : Microsoft.AspNetCore.Hosting.Abstraction
            // class : Microsoft.AspNetCore.Hosting.IWebHostBuilder
            IWebHostBuilder builder1 = builder;

            builder = CommonHostSetup.ConfigureWebHostBuilder(builder);

            // assembly : Microsoft.AspNetCore.Hosting
            // class : Microsoft.AspNetCore.Hosting.WebHostBuilderExtensions
            builder
                .Configure((WebHostBuilderContext context, IApplicationBuilder builder) =>
                    {
                        // assembly : Microsoft.AspNetCore.Http.Abstractions
                        // class : Microsoft.AspNetCore.Builder.IApplicationBuilder
                        IApplicationBuilder app2 = builder;
                        CommonSetup.SetupAppBuilder(app2);
                    })
                .UseStaticWebAssets();

            // assembly: Microsoft.AspNetCore.Server.Kestrel
            // class : Microsoft.AspNetCore.Hosting.WebHostBuilderKestrelExtensions
            // Asp.Net Core web app will always be hosted by the Kestrel server
            builder = builder
                .ConfigureKestrel((WebHostBuilderContext context, KestrelServerOptions configureOptions) =>
                    {

                    })
                .UseKestrel((WebHostBuilderContext context, KestrelServerOptions configureOptions) => { })
                .UseKestrelCore()
                .UseKestrelHttpsConfiguration();

            return builder;
        }

        static void ConfigureWebHostOptions(WebHostBuilderOptions options)
        {
            options.SuppressEnvironmentConfiguration = true;
        }
    }
}
