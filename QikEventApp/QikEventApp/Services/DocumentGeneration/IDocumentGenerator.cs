using Common.Models;
using QikEventApp.Services.PosterLayouts;

namespace QikEventApp.Services.DocumentGeneration
{
    /// <summary>
    /// Factory product interface for generating event PDF documents
    /// (such as promotional posters or session programmes).
    /// </summary>
    public interface IDocumentGenerator
    {
        /// <summary>
        /// Generates a PDF as a byte array for the specified event.
        /// Poster generators use <paramref name="layoutStrategy"/>; programme
        /// generators do not require a poster layout strategy.
        /// </summary>
        byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null);
    }
}