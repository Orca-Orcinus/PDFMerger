using FileAssist.Interfaces;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace FileAssist.Model
{
    public class LibreOfficeHelper
    {
        public const string SectionName = "LibreOffice";

        public string ExecutablePath { get; set; } = OperatingSystem.IsWindows()
            ? @"C:\Program Files\LibreOffice\program\soffice.exe"
            : "libreoffice";

        // Limit parallel LibreOffice processes (e.g., match CPU core count)
        public int MaxConcurrentConversions { get; set; } = Environment.ProcessorCount;
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
    }

    public sealed class LibreOfficeRunner(IOptions<LibreOfficeHelper> options) : ILibreOfficeRunner, IDisposable
    {
        private readonly LibreOfficeHelper _options = options.Value;
        private readonly SemaphoreSlim _semaphore = new(options.Value.MaxConcurrentConversions, options.Value.MaxConcurrentConversions);

        public async Task<Stream> ConvertToPdfAsync(
            Stream inputStream,
            string extension,
            CancellationToken cancellationToken = default)
        {
            // Wait asynchronously until a slot is free (prevents thread-pool starvation)
            await _semaphore.WaitAsync(cancellationToken);

            var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            var inputPath = Path.Combine(tempDir, $"input{extension}");
            var outputPath = Path.Combine(tempDir, "input.pdf");

            try
            {
                await using (var fileStream = File.Create(inputPath))
                {
                    await inputStream.CopyToAsync(fileStream, cancellationToken);
                }

                // Use a dedicated user profile per process so concurrent LibreOffice instances don't lock each other
                var userProfileUri = new Uri(Path.Combine(tempDir, "profile")).AbsoluteUri;

                var processInfo = new ProcessStartInfo
                {
                    FileName = _options.ExecutablePath,
                    Arguments = $"-env:UserInstallation={userProfileUri} --headless --convert-to pdf \"{inputPath}\" --outdir \"{tempDir}\"",
                    CreateNoWindow = true,
                    UseShellExecute = false
                };

                using var process = Process.Start(processInfo)
                    ?? throw new InvalidOperationException("Failed to start LibreOffice process.");

                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeoutCts.CancelAfter(_options.Timeout);

                await process.WaitForExitAsync(timeoutCts.Token);

                var resultStream = new MemoryStream();
                await using (var pdfFile = File.OpenRead(outputPath))
                {
                    await pdfFile.CopyToAsync(resultStream, cancellationToken);
                }

                resultStream.Position = 0;
                return resultStream;
            }
            finally
            {
                // Always release the semaphore slot, even if conversion fails or times out
                _semaphore.Release();

                if (Directory.Exists(tempDir))
                    Directory.Delete(tempDir, recursive: true);
            }
        }

        public void Dispose() => _semaphore.Dispose();
    }
}
