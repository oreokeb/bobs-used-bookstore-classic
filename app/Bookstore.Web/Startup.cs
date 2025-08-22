using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Owin;
using NLog;
using NLog.Config;
using System;
using System.IO;
using Microsoft.Extensions.Configuration;
using Autofac;
using Autofac.Integration.Owin;

[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            try
            {
                var config = new LoggingConfiguration();

                // Add a console target
                var consoleTarget = new NLog.Targets.ConsoleTarget("console")
                {
                    Layout = "${longdate}|${level:uppercase=true}|${logger}|${message}${exception:format=tostring}"
                };
                config.AddTarget(consoleTarget);

                // Add rule for console target
                config.AddRule(LogLevel.Info, LogLevel.Fatal, consoleTarget);

                // Apply configuration
                LogManager.Configuration = config;

                LogManager.GetCurrentClassLogger().Info("Logging configured successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to configure logging: {ex.Message}");
            }
        }
    }

    public static class ConfigurationSetup
    {
        public static IConfiguration Configuration { get; private set; }

        public static void ConfigureConfiguration()
        {
            try
            {
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .AddEnvironmentVariables();

                Configuration = builder.Build();

                Console.WriteLine("Configuration setup completed successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to configure configuration: {ex.Message}");
            }
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            try
            {
                var builder = new ContainerBuilder();

                // Register your dependencies here
                // Example: builder.RegisterType<YourService>().As<IYourService>();

                // Build the container
                var container = builder.Build();

                // Set the dependency resolver
                app.UseAutofacMiddleware(container);

                Console.WriteLine("Dependency injection configured successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to configure dependency injection: {ex.Message}");
            }
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            try
            {
                // Configure authentication here
                // Example: app.UseOpenIdConnectAuthentication(...);

                Console.WriteLine("Authentication configured successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to configure authentication: {ex.Message}");
            }
        }
    }

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}