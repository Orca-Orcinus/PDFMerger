using FileAssist.General;
using FileAssist.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FileAssist.Model
{
    [SupportedExtensions(".doc", ".docx", ".rtf", ".odt")]
    public sealed class WordToPdfConverter(ILibreOfficeRunner runner) : IDocumentConverter
    {
        public Task<Stream> ConvertToPdfAsync(Stream inputStream, CancellationToken cancellationToken = default)
            => runner.ConvertToPdfAsync(inputStream, ".docx", cancellationToken);
    }

    [SupportedExtensions(".xls", ".xlsx", ".csv", ".ods")]
    public sealed class ExcelToPdfConverter(ILibreOfficeRunner runner) : IDocumentConverter
    {
        public Task<Stream> ConvertToPdfAsync(Stream inputStream, CancellationToken cancellationToken = default)
            => runner.ConvertToPdfAsync(inputStream, ".xlsx", cancellationToken);
    }
}
