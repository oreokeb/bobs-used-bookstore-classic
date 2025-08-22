
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity;
using WebOptimizer;

namespace Bookstore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration sources
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true);
            builder.Configuration.AddEnvironmentVariables();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Configure connection string
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                connectionString = "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";
                // Add connection string to configuration if not already present
                builder.Services.Configure<ConnectionStringsOptions>(options =>
                {
                    options.BookstoreDatabaseConnection = connectionString;
                });
            }

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews();

            // Configure client-side validation
            builder.Services.AddMvc(options => {
                FilterConfig.RegisterGlobalFilters(options.Filters);
            }).AddViewOptions(options => {
                options.HtmlHelperOptions.ClientValidationEnabled =
                    bool.TryParse(builder.Configuration["ClientValidationEnabled"], out bool clientValidationEnabled) ?
                    clientValidationEnabled : true;
            });

            // Add bundling support
            builder.Services.AddWebOptimizer(pipeline => {
                BundleConfig.RegisterBundles(pipeline);
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            // Configure global exception handling
            app.UseExceptionHandler(errorApp => {
                errorApp.Run(async context => {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                    var exception = exceptionHandlerPathFeature?.Error;

                    logger.LogError(exception, "Unhandled exception");

                    await context.Response.WriteAsync("An error occurred. Please try again later.");
                });
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Use WebOptimizer for bundling and minification
            app.UseWebOptimizer();

            app.UseRouting();

            app.UseAuthorization();

            // Register areas
            app.UseEndpoints(endpoints => {
                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Register additional routes
                RouteConfig.RegisterRoutes(endpoints);
            });

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    public class ConnectionStringsOptions
    {
        public string BookstoreDatabaseConnection { get; set; }
    }

    // Placeholder classes for compatibility with the migrated code
    public static class FilterConfig
    {
        public static void RegisterGlobalFilters(Microsoft.AspNetCore.Mvc.Filters.FilterCollection filters)
        {
            // Exception handling is now done via middleware in Program.cs
// using app.UseExceptionHandler()
        }
    }

    public static class RouteConfig
    {
        public static void RegisterRoutes(IEndpointRouteBuilder routes)
        {
            // Additional routes can be added here
        }
    }

    public static class BundleConfig
    {
        public static void RegisterBundles(WebOptimizer.IAssetPipeline bundles)
        {
            // Bundle configuration
            bundles.AddCssBundle("/css/bundle", "css/**/*.css");
            bundles.AddJavaScriptBundle("/js/bundle", "js/**/*.js");
        }
    }

    public static class AreaRegistration
    {
        public static void RegisterAllAreas()
        {
            // This is handled by the area route registration in Program.cs
        }
    }
}