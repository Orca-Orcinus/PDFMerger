using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FileAssist.Interfaces
{
    public interface IDocumentConverter
    {
        Task<Stream> ConvertToPdfAsync(Stream inputStream, CancellationToken cancellationToken = default);
    }

    public interface IPdfConversionOrchestrator
    {
        Task<Stream> ConvertAsync(Stream inputStream, string fileName, CancellationToken cancellationToken = default);
        IReadOnlyCollection<string> GetSupportedExtensions();
    }
}
