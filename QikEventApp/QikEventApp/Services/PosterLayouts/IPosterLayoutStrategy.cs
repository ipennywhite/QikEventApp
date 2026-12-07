using Common.Models;

namespace QikEventApp.Services.PosterLayouts
{
    /// <summary>
    /// Strategy interface for rendering visually distinct event poster PDFs.
    /// </summary>
    public interface IPosterLayoutStrategy
    {
        byte[] GeneratePoster(Event eventItem);
    }
}