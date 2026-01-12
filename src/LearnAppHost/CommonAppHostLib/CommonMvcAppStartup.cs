using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;

namespace CommonAppHostLib
{
    public class CommonMvcAppStartup
    {
        IConfiguration _config;

        public CommonMvcAppStartup(IConfiguration config)
        {
            this._config = config;
        }

        public void ConfigureServices(IServiceCollection services) =>
            SetupServices(services);

        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            
            SetupAppBuilder(app);
        }

        #region Configure Services

        public static IServiceCollection SetupServices(IServiceCollection services)
        {

            services.AddAuthenticationCore();
            services.AddAuthorization();

            services.AddMvcCore((MvcOptions o) => ConfigureMvcOptions(o));

            return services;
        }

        public static void ConfigureMvcOptions(MvcOptions options)
        {
            // assembly : Microsoft.AspNetCore.Mvc.Core
            // class : Microsoft.AspNetCore.Mvc.MvcOptions
            MvcOptions o = options;

            o.AllowBindingHeaderValuesToNonStringModelTypes = true;
            o.AllowCombiningAuthorizeFilters = true;
            o.AllowEmptyInputInBodyModelBinding = true;
            o.AllowValidatingTopLevelNodes = true;
            IDictionary<string, CacheProfile> a1 = o.CacheProfiles;
            IList<IApplicationModelConvention> a2 = o.Conventions;
            FilterCollection a3 = o.Filters;
            InputFormatterExceptionPolicy a4 = o.InputFormatterExceptionPolicy;
        }

        #endregion

        #region Configure App

        public static IApplicationBuilder SetupAppBuilder(IApplicationBuilder app)
        {
            IServiceProvider provider = app.ApplicationServices;
            app.UseMvcWithDefaultRoute();

            return app;
        }

        #endregion
    }
}
