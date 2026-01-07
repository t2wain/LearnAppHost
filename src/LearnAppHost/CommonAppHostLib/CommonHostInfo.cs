using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using System;
using H1 = Microsoft.AspNetCore.Hosting;
using H2 = Microsoft.Extensions.Hosting;

namespace CommonAppHostLib
{
    public static class CommonHostInfo
    {
        public static void Environment(H1.IHostingEnvironment env)
        {
            Console.WriteLine($"Application Name: {env.ApplicationName}");
            Console.WriteLine($"Environment Name: {env.EnvironmentName}");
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
    }
}
