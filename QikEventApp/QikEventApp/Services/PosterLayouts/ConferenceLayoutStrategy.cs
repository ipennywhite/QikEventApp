using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QikEventApp.Services.PosterLayouts
{
    /// <summary>
    /// High-impact conference poster layout with a bold coloured header banner,
    /// large display heading, optional event image, and highlighted schedule/venue block.
    /// </summary>
    public class ConferenceLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            string? resolvedImagePath = ResolveImagePath(eventItem.ImagePath);

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1.5f, Unit.Centimetre);

                    page.Header().Background(Colors.Indigo.Darken3).Padding(20).Column(header =>
                    {
                        header.Spacing(4);
                        header.Item().Text(eventItem.Category.ToUpperInvariant())
                            .FontSize(11).Bold().FontColor(Colors.Amber.Lighten2);
                        header.Item().Text(eventItem.Title)
                            .FontSize(28).Bold().FontColor(Colors.White);
                    });

                    page.Content().PaddingTop(18).Column(col =>
                    {
                        col.Spacing(12);
                        col.Item().Text(eventItem.Description).FontSize(12);

                        if (!string.IsNullOrWhiteSpace(resolvedImagePath))
                        {
                            col.Item()
                                .Height(170)
                                .AlignCenter()
                                .Image(resolvedImagePath)
                                .FitArea();
                        }

                        col.Item().Background(Colors.Grey.Lighten4).Padding(14).Column(info =>
                        {
                            info.Spacing(6);
                            info.Item().Text($"Date: {eventItem.Date:dddd, dd MMMM yyyy HH:mm}").Bold();
                            info.Item().Text($"Venue: {eventItem.Venue}").Bold();
                            info.Item().Text($"Category: {eventItem.Category}");
                            info.Item().Text($"Organiser: {eventItem.Organiser}");
                            info.Item().Text($"Ticket Price: €{eventItem.TicketPrice:F2}").Bold();
                        });
                    });
                });
            }).GeneratePdf();
        }

        private static string? ResolveImagePath(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return null;

            string webRoot = Path.Combine(AppContext.BaseDirectory, "wwwroot");
            if (!Directory.Exists(webRoot))
            {
                webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            }

            string relativePath = imagePath
                .TrimStart('~', '/', '\\')
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar);

            string fullPath = Path.Combine(webRoot, relativePath);
            return File.Exists(fullPath) ? fullPath : null;
        }
    }
}