using FileAssist.Interfaces;
using FileAssist.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace FileAssist.General
{
    public static class DocumentConversionServiceExtensions
    {
        public static IServiceCollection AddDocumentConverters(
               this IServiceCollection services,
               IConfiguration? configuration = null,
               Action<LibreOfficeHelper>? configureOptions = null,
               params Assembly[] assembliesToScan)
        {
            // 1. Bind configuration from appsettings.json if provided, then apply code overrides
            var optionsBuilder = services.AddOptions<LibreOfficeHelper>();
            if (configuration is not null)
            {
                optionsBuilder.Bind(configuration.GetSection(LibreOfficeHelper.SectionName));
            }
            if (configureOptions is not null)
            {
                optionsBuilder.Configure(configureOptions);
            }

            // 2. Register Singleton runner so SemaphoreSlim throttles across all requests
            services.AddSingleton<ILibreOfficeRunner, LibreOfficeRunner>();

            // 3. Scan assemblies for IDocumentConverter implementations
            var assemblies = assembliesToScan.Length > 0
                ? assembliesToScan
                : [Assembly.GetCallingAssembly()];

            var converterTypes = assemblies
                .SelectMany(a => a.GetTypes())
                .Where(t => t is { IsClass: true, IsAbstract: false }
                            && typeof(IDocumentConverter).IsAssignableFrom(t));

            var registeredExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var type in converterTypes)
            {
                var attribute = type.GetCustomAttribute<SupportedExtensionsAttribute>();
                if (attribute is null || attribute.Extensions.Count == 0)
                {
                    throw new InvalidOperationException(
                        $"Converter '{type.Name}' must be decorated with [{nameof(SupportedExtensionsAttribute)}].");
                }

                foreach (var extension in attribute.Extensions)
                {
                    if (!registeredExtensions.Add(extension))
                    {
                        throw new InvalidOperationException(
                            $"Duplicate converter registration detected for extension '{extension}'.");
                    }

                    services.AddKeyedTransient(typeof(IDocumentConverter), extension, type);
                }
            }

            // 4. Register Orchestrator with the discovered extension list
            IReadOnlyCollection<string> extensionSnapshot = registeredExtensions.Order().ToArray();
            services.AddScoped<IPdfConversionOrchestrator>(sp =>
                new PdfConversionOrchestrator(sp, extensionSnapshot));

            return services;
        }
    }
}
