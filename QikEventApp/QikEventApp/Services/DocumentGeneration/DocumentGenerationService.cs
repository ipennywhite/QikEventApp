using Common.Models;
using QikEventApp.Services.DocumentStorage;
using QikEventApp.Services.PosterLayouts;

namespace QikEventApp.Services.DocumentGeneration
{
    /// <summary>
    /// Coordinates PDF generation (via Factory and Strategy patterns) and
    /// document delivery/storage (via the configured IDocumentStorage implementation).
    /// </summary>
    public class DocumentGenerationService
    {
        private readonly IDocumentStorage _documentStorage;
        private readonly EventDocumentFactory _factory;

        /// <summary>
        /// Injects IDocumentStorage and EventDocumentFactory through constructor injection.
        /// </summary>
        public DocumentGenerationService(IDocumentStorage documentStorage, EventDocumentFactory factory)
        {
            _documentStorage = documentStorage;
            _factory = factory;
        }

        /// <summary>
        /// Saves or processes the generated PDF bytes using the injected IDocumentStorage.
        /// </summary>
        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            return _documentStorage.Save(pdfBytes, fileName);
        }

        /// <summary>
        /// Generates a Poster or Programme PDF for the given event using the Factory
        /// pattern for document type and Strategy pattern for poster layout.
        /// </summary>
        public byte[] GenerateDocument(Event eventItem, string documentType, string? layout = null)
        {
            // Obtain the appropriate document generator (PosterGenerator or ProgrammeGenerator).
            IDocumentGenerator generator = _factory.CreateGenerator(documentType);

            // Resolve the poster layout strategy only when generating a poster.
            IPosterLayoutStrategy? layoutStrategy = null;
            if (documentType.Equals("poster", StringComparison.OrdinalIgnoreCase))
            {
                layoutStrategy = (layout ?? "professional").ToLowerInvariant() switch
                {
                    "minimal" => new MinimalLayoutStrategy(),
                    "conference" => new ConferenceLayoutStrategy(),
                    _ => new ProfessionalLayoutStrategy()
                };
            }

            return generator.Generate(eventItem, layoutStrategy);
        }
    }
}