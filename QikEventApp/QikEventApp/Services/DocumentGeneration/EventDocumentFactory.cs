namespace QikEventApp.Services.DocumentGeneration
{
    /// <summary>
    /// Factory class responsible for creating the appropriate <see cref="IDocumentGenerator"/>
    /// based on the requested document type ("poster" or "programme").
    /// </summary>
    public class EventDocumentFactory
    {
        public IDocumentGenerator CreateGenerator(string documentType)
        {
            if (string.IsNullOrWhiteSpace(documentType))
            {
                throw new ArgumentException("Document type must be specified.", nameof(documentType));
            }

            return documentType.Trim().ToLowerInvariant() switch
            {
                "poster" => new PosterGenerator(),
                "programme" => new ProgrammeGenerator(),
                _ => throw new ArgumentException($"Unsupported document type '{documentType}'.", nameof(documentType))
            };
        }
    }
}