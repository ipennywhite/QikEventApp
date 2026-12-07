namespace QikEventApp.Services.DocumentStorage
{
    /// <summary>
    /// Storage strategy that does not persist files to disk and instead
    /// converts the generated PDF bytes into a Base64-encoded string.
    /// </summary>
    public class NoSaveDocumentStorage : IDocumentStorage
    {
        public string Save(byte[] pdfBytes, string fileName)
        {
            // Return Base64 representation without writing any file to storage.
            return Convert.ToBase64String(pdfBytes);
        }
    }
}