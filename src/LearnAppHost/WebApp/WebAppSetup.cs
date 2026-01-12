using CommonAppHostLib;
using Microsoft.AspNetCore.HttpLogging;

namespace WebApp
{
    public static class WebAppSetup
    {
        /// <summary>
        /// Using minimal hosting components
        /// WebApplicationBuilder and WebApplication
        /// </summary>
        /// <param name="args"></param>
        public static void RunWebApp(string[] args)
        {
            // Configure DI, Logging, configuration, web host
            WebApplicationBuilder builder = CreateWebAppBuilder1(args);
            builder = SetupWebAppBuilder(builder, args);

            // assembly : Microsoft.AspNetCore
            // class : Microsoft.AspNetCore.Builder.WebApplication
            WebApplication app = BuildWebApp(builder);

            IHost app1 = app;
            IApplicationBuilder app2 = app;
            IEndpointRouteBuilder app3 = app;

            // Setup aps.net core middlewares for various web frameworks
            CommonSetup.SetupAppBuilder(app);
            SetupEndPoints(app);

            app.Run();
        }

        #region WebApplicationBuilder

        public static WebApplicationBuilder CreateWebAppBuilder1(string[] args) =>
            // assembly : Microsoft.AspNetCore
            // class : Microsoft.AspNetCore.Builder.WebApplicationBuilder
            WebApplication.CreateBuilder(args);

        public static WebApplicationBuilder CreateWebAppBuilder2(WebApplicationOptions options) =>
            WebApplication.CreateBuilder(options);

        public static WebApplicationBuilder CreateWebAppBuilder3(WebApplicationOptions options) =>
            WebApplication.CreateEmptyBuilder(options);

        public static WebApplicationBuilder CreateWebAppBuilder4(WebApplicationOptions options) =>
            WebApplication.CreateSlimBuilder(options);

        public static WebApplicationOptions CreateWebAppOptions(string[] args) =>
            new WebApplicationOptions
            {
                // cmd line arg : --applicationName
                // env var : ASPNETCORE_APPLICATIONNAME 
                ApplicationName = "", 
                Args = args,
                // --contentRoot
                // ASPNETCORE_CONTENTROOT
                ContentRootPath = "", // app current directory
                // --environment
                // ASPNETCORE_ENVIRONMENT
                EnvironmentName = "", // Production, Development, Stage, Custom 
                WebRootPath = "" // directory for static files content
            };

        public static WebApplicationBuilder SetupWebAppBuilder(WebApplicationBuilder builder, string[] args)
        {
            // Configuration
            ConfigurationManager config = builder.Configuration;
            CommonSetup.SetupConfiguration(config);

            // Build at any time to get new instance
            //IConfigurationManager config4 = config;
            //IConfigurationRoot root = config4.Build();

            // Environment
            IWebHostEnvironment env = builder.Environment;

            // Services
            IServiceCollection services = builder.Services;
            CommonSetup.SetupServiceCollection(services);

            // Build at any time to get new instance
            //IServiceProvider provider = services.BuildServiceProvider();

            // Logging
            ILoggingBuilder logging = builder.Logging;
            CommonSetup.SetupLogging(logging);

            if (env.IsDevelopment())
            {
                // assembly : Microsoft.AspNetCore.HttpLogging
                // class : Microsoft.Extensions.DependencyInjection.HttpLoggingServicesExtensions
                services.AddHttpLogging((HttpLoggingOptions options) =>
                {
                    options.LoggingFields = HttpLoggingFields.RequestProperties;
                });
            }

            // WebHost
            ConfigureWebHostBuilder webhost = builder.WebHost;
            IWebHostBuilder webhost2 = webhost;
            HostSetup.ConfigureWebHostBuilder(webhost);

            // Host
            ConfigureHostBuilder host = builder.Host;
            IHostBuilder host2 = host;
            CommonHostSetup.ConfigureHostBuilder(host, args);
            HostSetup.ConfigureWebHostBuilder(host);

            return builder;
        }

        #endregion

        #region WebApplication

        // Configure Framework Libraries
        // WebApi, MVC, Blazor, MinimalApi, etc.
        public static WebApplication BuildWebApp(WebApplicationBuilder builder)
        {
            // assembly : Microsoft.AspNetCore
            // class : Microsoft.AspNetCore.Builder.WebApplication
            WebApplication app =  builder.Build();

            // assembly : Microsoft.AspNetCore.Http.Abstractions
            // interface : Microsoft.AspNetCore.Builder.IApplicationBuilder
            IApplicationBuilder app2 = app;

            IEndpointRouteBuilder app3 = app;
            IHost app4 = app;

            IConfiguration config = app.Configuration;

            // assembly : Microsoft.AspNetCore.Http.Abstractions
            // interface : Microsoft.AspNetCore.Builder.IWebHostEnvironment
            IWebHostEnvironment env = app.Environment;

            IServiceProvider provider = app.Services;
            ILogger logger = app.Logger;

            ICollection<string> urls = app.Urls;

            if (env.IsDevelopment())
            {
                app.UseHttpLogging();
            }

            return app;
        }

        public static WebApplication BuildWebApp2()
        {
            WebApplication app = WebApplication.Create([]);
            return app;
        }

        #endregion

        #region IEndpointRouteBuilder

        public static void SetupEndPoints(WebApplication webapp)
        {
            IEndpointRouteBuilder rtbuilder = webapp;
            SetupEndPoints(rtbuilder);
        }

        public static void SetupEndPoints(IEndpointRouteBuilder rtbuilder)
        {
            // assembly : Microsoft.AspNetCore.Routing
            // class : Microsoft.AspNetCore.Builder.EndPointRouterBuilderExtensions
            rtbuilder.MapGet("/", () => "Hello World!");
        }

        #endregion
    }
}
