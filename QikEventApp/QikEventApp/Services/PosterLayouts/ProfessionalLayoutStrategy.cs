using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QikEventApp.Services.PosterLayouts
{
    /// <summary>
    /// Formal poster layout featuring a centred title, optional event image,
    /// divider rule, and a bordered summary card for key event details.
    /// </summary>
    public class ProfessionalLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            string? resolvedImagePath = ResolveImagePath(eventItem.ImagePath);

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(12).FontColor(Colors.Grey.Darken4));

                    page.Content().Column(col =>
                    {
                        col.Spacing(14);
                        col.Item().AlignCenter().Text(eventItem.Category.ToUpperInvariant())
                            .FontSize(11).SemiBold().FontColor(Colors.Blue.Darken2);
                        col.Item().AlignCenter().Text(eventItem.Title)
                            .FontSize(26).Bold().FontColor(Colors.Black);
                        col.Item().LineHorizontal(1.5f).LineColor(Colors.Blue.Darken2);

                        if (!string.IsNullOrWhiteSpace(resolvedImagePath))
                        {
                            col.Item()
                                .Height(180)
                                .AlignCenter()
                                .Image(resolvedImagePath)
                                .FitArea();
                        }

                        col.Item().AlignCenter().Text(eventItem.Description).FontSize(12);

                        col.Item().PaddingTop(12)
                            .Border(1).BorderColor(Colors.Grey.Lighten1).Padding(14)
                            .Column(box =>
                            {
                                box.Spacing(6);
                                box.Item().Text($"Date: {eventItem.Date:dddd, dd MMMM yyyy HH:mm}");
                                box.Item().Text($"Venue: {eventItem.Venue}");
                                box.Item().Text($"Category: {eventItem.Category}");
                                box.Item().Text($"Organiser: {eventItem.Organiser}");
                                box.Item().Text($"Ticket Price: €{eventItem.TicketPrice:F2}").Bold();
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