using CommonAppHostLib.ConfigExample;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;

namespace CommonAppHostLib
{
    public static class CommonSetup
    {

        #region IConfigurationBuilder

        // Get new instance of root configuration at any time
        public static IConfiguration GetConfiguration()
        {
            var config = SetupConfiguration();
            return GetConfiguration(config);
        }

        // Get new instance of root configuration at any time
        public static IConfiguration GetConfiguration(IConfigurationBuilder config) =>
            config.Build();

        public static IConfigurationBuilder SetupConfiguration(IConfigurationBuilder config)
        {
            // assembly : Microsoft.Extensions.Configuration.CommandLine
            // class : Microsoft.Extensions.Configuration.CommandLineConfigurationExtensions
            var buider = config.AddCommandLine(new string[] { });

            // assembly : Microsoft.Extensions.Configuration.Ini
            // class : Microsoft.Extensions.Configuration.IniConfigurationExtensions
            buider = buider.AddIniFile("");

            // assembly : Microsoft.Extensions.Configuration.EnvironmentVariables
            // class : Microsoft.Extensions.Configuration.EnvironmentVariablesExtensions
            buider = buider.AddEnvironmentVariables();

            // assembly : Microsoft.Extensions.Configuration.Json
            // class : Microsoft.Extensions.Configuration.JsonConfigurationExtensions
            buider = buider.AddJsonFile("");

            // assembly : Microsoft.Extensions.Configuration.KeyPerFile
            // class : Microsoft.Extensions.Configuration.KeyPerFileConfigurationBuilderExtensions
            buider = buider.AddKeyPerFile("");

            // assembly : Microsoft.Extensions.Configuration.UserSecrets
            // class : Microsoft.Extensions.Configuration.UserSecretsConfigurationExtensions
            buider = buider.AddUserSecrets("");

            // assembly : Microsoft.Extensions.Configuration.Xml
            // class : Microsoft.Extensions.Configuration.XmlConfigurationExtensions
            buider = buider.AddXmlFile("");

            return buider;
        }

        public static void SetupOptionsConfig(IConfiguration config, IServiceCollection services)
        {
            // assembly : Microsoft.Extensions.Options.ConfigurationExtensions
            // class : Microsoft.Extensions.DependencyInjection.OptionsConfigurationServiceCollectionExtensions

            int mode = 0;
            switch (mode) {
                case 0:
                    // Options pattern including binding and DI
                    services.Configure<MyAppConfig>(config.GetSection("MyAppConfig"));
                    break;
                case 1:
                    // Options pattern including binding and DI
                    services.Configure<MyAppConfig>(options =>
                    {
                        options.AppName = "";
                        options.AppType = "";
                    });
                    break;
                case 2:
                    var o1 = new MyAppConfig();
                    config.GetSection("MyAppConfig").Bind(o1);
                    break;
            }
        }

        public static ConfigurationManager SetupConfiguration()
        {
            var config = new ConfigurationManager();
            IConfiguration config2 = config;
            IConfigurationBuilder config3 = config;
            IConfigurationManager config4 = config;
            IConfigurationRoot config5 = config;

            SetupConfiguration(config);
            return config;
        }

        #endregion

        #region Logging

        public static ILoggingBuilder SetupLogging(ILoggingBuilder logging)
        {
            // assembly : Microsoft.Extensions.Logging.Console
            // class : Microsoft.Extensions.Logging.ConsoleLoggerExtensions
            var builder = logging.AddConsole();

            // assembly : Microsoft.Extensions.Logging.Console
            // class : Microsoft.Extensions.Logging.ConsoleLoggerExtensions
            builder = builder.AddDebug();

            // assembly : Microsoft.Extensions.Logging.EventLog
            // class : Microsoft.Extensions.Logging.EventLoggerFactoryExtensions
            builder = builder.AddEventLog();

            // assembly : Microsoft.Extensions.Logging.EventSource
            // class : Microsoft.Extensions.Logging.EventSourceLoggerFactoryExtensions
            builder = builder.AddEventSourceLogger();

            // assembly : Microsoft.Extensions.Logging.TraceSource
            // class : Microsoft.Extensions.Logging.TraceSourceFactoryExtensions
            builder = builder.AddTraceSource("");

            builder = builder.AddFilter("Microsoft.AspNetCore.HttpLogging", LogLevel.Information);

            return builder;
        }

        public static void SetupLoggingConfig(ILoggingBuilder logging, IConfiguration config)
        {
            // assembly : Microsoft.Extensions.Logging.Configuration
            // class : Microsoft.Extensions.Logging.LoggingBuilderExtensions
            logging.AddConfiguration(config);
        }

        #endregion

        #region Services

        // Get new instance of service provider at any time
        public static IServiceProvider GetServiceProvider()
        {
            var services = new ServiceCollection();
            SetupServiceCollection(services);
            return services.BuildServiceProvider();
        }

        // Get new instance of service provider at any time
        public static IServiceProvider GetServiceProvider(IServiceCollection services) => 
            services.BuildServiceProvider();

        public static IServiceCollection SetupServiceCollection(IServiceCollection services)
        {
            services.AddScoped<ExampleBO>();
            return services;
        }

        #endregion

        public static IApplicationBuilder SetupAppBuilder(IApplicationBuilder builder)
        {
            // assembly : Microsoft.AspNetCore.Http.Abstractions
            // class : Microsoft.AspNetCore.Builder.IApplicationBuilder
            IApplicationBuilder app2 = builder;

            // class : Microsoft.AspNetCore.Builder.MapExtensions
            // class : Microsoft.AspNetCore.Builder.MapWhenExtensions
            // class : Microsoft.AspNetCore.Builder.RunExtensions
            // class : Microsoft.AspNetCore.Builder.UseMiddlewareExtensions
            // class : Microsoft.AspNetCore.Builder.UsePathBaseExtensions
            // class : Microsoft.AspNetCore.Builder.UseWhenExtensions

            return builder;
        }

    }
}
