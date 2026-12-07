namespace QikEventApp.Services.DocumentStorage
{
    /// <summary>
    /// Abstraction for handling generated PDF byte arrays (either returning
    /// them directly/encoded without saving or persisting them to hosted storage).
    /// </summary>
    public interface IDocumentStorage
    {
        /// <summary>
        /// Processes or stores a generated PDF and returns a string result
        /// (e.g., a Base64 string or a public/relative download URL).
        /// </summary>
        string Save(byte[] pdfBytes, string fileName);
    }
}