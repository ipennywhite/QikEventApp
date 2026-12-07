using Common.Models;
using QikEventApp.Services.PosterLayouts;

namespace QikEventApp.Services.DocumentGeneration
{
    /// <summary>
    /// Concrete document generator that delegates poster rendering to a
    /// supplied <see cref="IPosterLayoutStrategy"/> implementation.
    /// </summary>
    public class PosterGenerator : IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            if (layoutStrategy == null)
            {
                throw new ArgumentNullException(
                    nameof(layoutStrategy),
                    "A poster layout strategy must be provided when generating a poster.");
            }

            // Delegate layout and PDF creation to the selected Strategy.
            return layoutStrategy.GeneratePoster(eventItem);
        }
    }
}