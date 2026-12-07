using Microsoft.AspNetCore.Hosting;

namespace QikEventApp.Services.DocumentStorage
{
    /// <summary>
    /// Storage strategy that saves generated PDFs to a folder under wwwroot
    /// on the hosted web application and returns the accessible URL path.
    /// </summary>
    public class HostedDocumentStorage : IDocumentStorage
    {
        private readonly IWebHostEnvironment _environment;

        /// <summary>
        /// Injects IWebHostEnvironment so the physical wwwroot path can be resolved safely.
        /// </summary>
        public HostedDocumentStorage(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public string Save(byte[] pdfBytes, string fileName)
        {
            // Ensure the target directory exists inside wwwroot so files can be served via URL.
            string targetFolder = Path.Combine(_environment.WebRootPath, "generated-docs");
            Directory.CreateDirectory(targetFolder);

            // Prefix with a GUID to prevent filename collisions across generated documents.
            string safeFileName = $"{Guid.NewGuid()}_{Path.GetFileName(fileName)}";
            string fullPath = Path.Combine(targetFolder, safeFileName);

            File.WriteAllBytes(fullPath, pdfBytes);

            // Return the relative URL path where the hosted document can be downloaded.
            return $"/generated-docs/{safeFileName}";
        }
    }
}