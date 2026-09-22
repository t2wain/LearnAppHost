using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.Metrics;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;

namespace CommonAppHostLib
{

    /// <summary>
    /// Using generic hosting components
    /// Host, IHostBuilder, IWebHostBuilder, IWebHost
    /// HostApplicationBuilder
    /// </summary>
    public static class CommonHostSetup
    {

        /// <summary>
        /// Setup app host with HostApplicationBuilder
        /// </summary>
        public static void RunHostApp(string[] args)
        {
            HostApplicationBuilderSettings settings = CreateHostSettings(args);
            HostApplicationBuilder builder = CreateHostAppBuilder1(settings);
            IHostApplicationBuilder builder1 = builder;

            // Configuration
            ConfigurationManager config = builder.Configuration;
            CommonSetup.SetupConfiguration(config);
            CommonSetup.SetupOptionsConfig(config, builder.Services);

            // Logging
            ILoggingBuilder logging = builder.Logging;
            CommonSetup.SetupLogging(logging);
            CommonSetup.SetupLoggingConfig(logging, config);

            IHostEnvironment env = builder.Environment;
            CommonHostInfo.Environment(env);

            // Services
            int option = 0;
            if (option == 1)
                CommonSetup.SetupServiceCollection(builder);
            else
            {
                IServiceCollection services = builder.Services;
                CommonSetup.SetupServiceCollection(services);
            }

            // Host
            IHost host = builder.Build();
            IServiceProvider provider = host.Services;

            host.Run();
        }

        /// <summary>
        /// Setup app host with IHostBuilder
        /// </summary>
        public static void RunHost(string[] args)
        {
            IHostBuilder builder = CreateHostBuilder(args);
            builder = ConfigureHostBuilder(builder, args);

            // assembly : Microsoft.Extensions.Hosting.Abstractions
            // class : Microsoft.Extensions.Hosting.IHost
            IHost host = builder.Build();
            IServiceProvider provider = host.Services;

            host.Run();
        }

        /// <summary>
        /// Setup app host with IWebHostBuilder
        /// </summary>
        public static void RunWebHost(string[] args)
        {
            // assembly : Microsoft.AspNetCore.Hosting
            // class : Microsoft.AspNetCore.Hosting.WebHostBuilder
            IWebHostBuilder builder = new WebHostBuilder();
            builder = ConfigureWebHostBuilder(builder);

            // assembly : Microsoft.Extensions.Hosting.Abstractions
            // class : Microsoft.Extensions.Hosting.IWebHost
            IWebHost host = builder.Build();
            IServiceProvider provider = host.Services;

            // assembly : Microsoft.AspNetCore.Http.Features
            // class : icrosoft.AspNetCore.Http.Features.FeatureCollection
            IFeatureCollection features = host.ServerFeatures;

            host.Run();
        }

        #region HostApplicationBuilder

        public static HostApplicationBuilder CreateHostAppBuilder1(HostApplicationBuilderSettings settings)
        {
            // assembly : Microsoft.Extension.Hosting
            // class : Microsoft.Extension.Hosting.Host
            // class : Microsoft.Extension.Hosting.HostApplicationBuilder
            HostApplicationBuilder builder = Host.CreateApplicationBuilder(settings);

            // assembly : Microsoft.Extensions.Hosting.Abstractions
            // class : Microsoft.Extensions.Hosting.IHostApplicationBuilder
            IHostApplicationBuilder builder2 = builder;

            return builder;
        }

        public static HostApplicationBuilder CreateHostAppBuilder2()
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder();
            IHostApplicationBuilder builder2 = builder;
            return builder;
        }

        public static HostApplicationBuilder CreateHostAppBuilder3(HostApplicationBuilderSettings settings)
        {
            HostApplicationBuilder builder = Host.CreateEmptyApplicationBuilder(settings);
            return builder;
        }

        public static HostApplicationBuilderSettings CreateHostSettings(string[] args) =>
            new HostApplicationBuilderSettings()
            {
                Args = args,
                ApplicationName = "",
                EnvironmentName = "",
                ContentRootPath = "",
                Configuration = CommonSetup.SetupConfiguration(),
            };

        #endregion

        #region IHostBuilder

        public static IHostBuilder CreateHostBuilder(string[] args)
        {
            // assembly : Microsoft.Extension.Hosting
            // class : Microsoft.Extension.Hosting.Host
            // assembly : Microsoft.Extensions.Hosting.Abstractions
            // class : Microsoft.Extensions.Hosting.IHostBuilder
            IHostBuilder builder = Host.CreateDefaultBuilder(args);

            return builder;
        }

        public static IHostBuilder ConfigureHostBuilder(IHostBuilder builder, string[] args)
        {
            // assembly : Microsoft.Extension.Hosting
            // class : Microsoft.Extension.Hosting.HostingHostBuilderExtensions
            var b = builder
                .UseDefaultServiceProvider((HostBuilderContext context, ServiceProviderOptions configure) => 
                {
                    if (context.HostingEnvironment.IsDevelopment())
                    {
                        configure.ValidateScopes = true;
                    }
                    configure.ValidateOnBuild = true;

                })
                .ConfigureAppConfiguration((HostBuilderContext context, IConfigurationBuilder config) =>
                {
                    CommonHostInfo.Environment(context.HostingEnvironment);
                })
                .ConfigureDefaults(args)
                .ConfigureHostOptions((HostBuilderContext context, HostOptions options) =>
                {
                    IConfiguration config = context.Configuration;
                    ConfigureHostOptions(options);
                })
                .ConfigureLogging((HostBuilderContext context, ILoggingBuilder logging) =>
                {
                    IConfiguration config = context.Configuration;
                    CommonSetup.SetupLogging(logging);
                    CommonSetup.SetupLoggingConfig(logging, context.Configuration);
                })
                .ConfigureMetrics((HostBuilderContext context, IMetricsBuilder builder1) => { })
                .ConfigureServices((HostBuilderContext context, IServiceCollection services) =>
                {
                    IConfiguration config = context.Configuration;
                    CommonHostInfo.ReadContext(context);
                    CommonSetup.SetupServiceCollection(services);
                });

            return b;
        }

        #endregion

        #region IWebHostBuilder

        public static IWebHostBuilder ConfigureWebHostBuilder(IWebHostBuilder builder)
        {
            // assembly : Microsoft.Extension.Hosting.Abstraction
            // class : Microsoft.Extension.Hosting.IWebHostBuilder
            IWebHostBuilder builder1 = builder;

            // assembly : Microsoft.AspNetCore.Hosting
            // class : Microsoft.AspNetCore.Hosting.WebHostBuilderExtensions
            builder = builder
                .UseStartup<AppStartup>()
                .UseDefaultServiceProvider((WebHostBuilderContext context, ServiceProviderOptions configure) =>
                {
                    // assembly : Microsoft.AspNetCore.Hosting.Abstractions
                    // class : Microsoft.AspNetCore.Hosting.WebHostBuilderContext
                    WebHostBuilderContext context2 = context;
                    Microsoft.AspNetCore.Hosting.IHostingEnvironment env = context.HostingEnvironment;
                    CommonHostInfo.ReadContext(context);

                    if (env.IsDevelopment())
                    {
                        configure.ValidateScopes = true;
                    }
                    configure.ValidateOnBuild = true;
                })
                .Configure((IApplicationBuilder builder2) =>
                {
                    // assembly : Microsoft.AspNetCore.Http.Abstractions
                    // class : Microsoft.AspNetCore.Builder.IApplicationBuilder
                    IApplicationBuilder app2 = builder2;
                    CommonSetup.SetupAppBuilder(app2);
                })
                .ConfigureAppConfiguration((WebHostBuilderContext context, IConfigurationBuilder config) =>
                {
                    CommonSetup.SetupConfiguration(config);
                })
                .ConfigureLogging((WebHostBuilderContext context, ILoggingBuilder logging) =>
                {
                    CommonSetup.SetupLogging(logging);
                });

            // assembly : Microsoft.AspNetCore
            // class : Microsoft.AspNetCore.Builder.IWebHostBuilder
            builder = builder
                .ConfigureAppConfiguration((WebHostBuilderContext context, IConfigurationBuilder config) =>
                {
                    CommonSetup.SetupConfiguration(config);
                })
                .ConfigureServices((WebHostBuilderContext context, IServiceCollection services) => { });

            // assembly : Microsoft.AspNetCore.Server.IIS
            // class : Microsoft.AspNetCore.Hosting.WebHostBuilderIISExtensions
            builder = builder
                .UseIIS();

            // assembly : Microsoft.AspNetCore.Server.IISIntegration
            // class : Microsoft.AspNetCore.Hosting.WebHostBuilderIISExtensions
            builder = builder
                .UseIISIntegration();

            IServer server = null;
            IConfiguration configuration = null;

            // assembly : Microsoft.AspNetCore.Hosting.Abstractions
            // class : Microsoft.AspNetCore.Hosting.HostingAbstractionsWebHostBuilderExtensions
            builder = builder
                .CaptureStartupErrors(true)
                .PreferHostingUrls(true)
                .SuppressStatusMessages(true)
                .UseConfiguration(configuration)
                .UseContentRoot("")
                .UseEnvironment("")
                .UseServer(server)
                .UseShutdownTimeout(TimeSpan.FromMinutes(1))
                .UseStartup(typeof(AppStartup))
                .UseUrls("", "")
                .UseWebRoot("");

            return builder;
        }

        public static void ConfigureHostOptions(HostOptions options)
        {
            options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore;
            options.ServicesStopConcurrently = true;
            options.ServicesStartConcurrently = true;
            options.ShutdownTimeout = TimeSpan.FromSeconds(1);
            options.StartupTimeout = TimeSpan.FromSeconds(1);
        }

        #endregion

    }
}
