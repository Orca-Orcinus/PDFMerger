using FileAssist.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FileAssist.General
{
    public class PdfConversionOrchestrator(IServiceProvider serviceProvider,IReadOnlyCollection<string> supportedExtensions) : IPdfConversionOrchestrator
    {
        public async Task<Stream> ConvertAsync(
            Stream inputStream,
            string fileName,
            CancellationToken cancellationToken = default)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            // Dynamically resolves the registered converter for ".docx", ".xlsx", etc.
            var converter = serviceProvider.GetKeyedService<IDocumentConverter>(extension)
                ?? throw new NotSupportedException($"File extension '{extension}' is not supported.");

            return await converter.ConvertToPdfAsync(inputStream, cancellationToken);
        }

        public IReadOnlyCollection<string> GetSupportedExtensions() => supportedExtensions;
    }
}
