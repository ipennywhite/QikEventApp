using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QikEventApp.Services.PosterLayouts
{
    /// <summary>
    /// Clean, low-clutter poster layout with a left-aligned title,
    /// generous whitespace, and understated typography.
    /// </summary>
    public class MinimalLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2.5f, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(11).FontColor(Colors.Grey.Darken3));

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);
                        col.Item().AlignLeft().Text(eventItem.Title).FontSize(24).Light();
                        col.Item().AlignLeft().Text($"{eventItem.Category}  |  {eventItem.Date:dd MMM yyyy, HH:mm}")
                            .FontSize(10).FontColor(Colors.Grey.Medium);
                        col.Item().PaddingVertical(8).Text(eventItem.Description);
                        col.Item().Text($"Venue: {eventItem.Venue}");
                        col.Item().Text($"Organiser: {eventItem.Organiser}");
                        col.Item().Text($"Ticket Price: €{eventItem.TicketPrice:F2}");
                    });
                });
            }).GeneratePdf();
        }
    }
}