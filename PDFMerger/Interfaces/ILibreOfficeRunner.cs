using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FileAssist.Interfaces
{
    public interface ILibreOfficeRunner
    {
        Task<Stream> ConvertToPdfAsync(Stream inputStream, string extension, CancellationToken cancellationToken = default);
    }
}
