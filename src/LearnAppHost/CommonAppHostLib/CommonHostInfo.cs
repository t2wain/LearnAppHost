using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using H1 = Microsoft.AspNetCore.Hosting;
using H2 = Microsoft.Extensions.Hosting;

namespace CommonAppHostLib
{
    public static class CommonHostInfo
    {
        public static void Environment(H1.IHostingEnvironment env)
        {
            // env : DOTNET_APPLICATIONNAME
            // env : ASPNETCORE_APPLICATIONNAME
            // args : --applicationName
            Console.WriteLine($"Application Name: {env.ApplicationName}");

            // env : DOTNET_DEVELOPMENT (development, production, staging)
            // env : ASPNETCORE_DEVELOPMENT
            // args : --environment
            Console.WriteLine($"Environment Name: {env.EnvironmentName}");

            // --contentRoot
            // ASPNETCORE_CONTENTROOT
            Console.WriteLine($"ContentRoot Path: {env.ContentRootPath}");

            Console.WriteLine($"WebRootPath: {env.WebRootPath}");
            Console.WriteLine($"IsDevelopment: {env.IsDevelopment()}");
            Console.WriteLine($"IsProduction: {env.IsProduction()}");
            Console.WriteLine($"IsStaging: {env.IsStaging()}");
            Console.WriteLine($"IsEnvironment: {env.IsEnvironment("Custom")}");
        }

        public static void Environment(H2.IHostEnvironment env)
        {
            Console.WriteLine($"Application Name: {env.ApplicationName}");
            Console.WriteLine($"Environment Name: {env.EnvironmentName}");
            Console.WriteLine($"ContentRoot Path: {env.ContentRootPath}");
            //Console.WriteLine($"WebRootPath: {env.WebRootPath}");
            Console.WriteLine($"IsDevelopment: {env.IsDevelopment()}");
            Console.WriteLine($"IsProduction: {env.IsProduction()}");
            Console.WriteLine($"IsStaging: {env.IsStaging()}");
            Console.WriteLine($"IsEnvironment: {env.IsEnvironment("Custom")}");
        }

        public static void ReadContext(HostBuilderContext context)
        {
            IHostEnvironment env = context.HostingEnvironment;
            IConfiguration config = context.Configuration;
            IDictionary<object, object> props = context.Properties;
        }

        public static void ReadContext(WebHostBuilderContext context)
        {
            H1.IHostingEnvironment env = context.HostingEnvironment;
            IConfiguration config = context.Configuration;
        }
    }
}
