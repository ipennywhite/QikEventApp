using Common.Models;
using QikEventApp.Services.PosterLayouts;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QikEventApp.Services.DocumentGeneration
{
    /// <summary>
    /// Concrete document generator that produces an Event Programme PDF
    /// containing event details and a chronological timetable of sessions.
    /// </summary>
    public class ProgrammeGenerator : IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1.5f, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(11).FontColor(Colors.Grey.Darken4));

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);

                        // Main event details
                        col.Item().Text($"{eventItem.Title} — Event Programme")
                            .FontSize(22).Bold().FontColor(Colors.Blue.Darken3);

                        col.Item().Text($"Date: {eventItem.Date:dddd, dd MMMM yyyy HH:mm} | Venue: {eventItem.Venue}")
                            .FontSize(11).SemiBold();

                        col.Item().Text($"Category: {eventItem.Category} | Organiser: {eventItem.Organiser} | Ticket Price: €{eventItem.TicketPrice:F2}")
                            .FontSize(10).FontColor(Colors.Grey.Darken2);

                        col.Item().Text(eventItem.Description);
                        col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                        col.Item().Text("Session Timetable").FontSize(16).Bold().FontColor(Colors.Blue.Darken2);

                        // Session schedule table (titles, speakers, times, and rooms)
                        if (eventItem.Sessions != null && eventItem.Sessions.Any())
                        {
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(2.2f);
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(1.5f);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Time").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Session").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Speaker").Bold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(6).Text("Room").Bold();
                                });

                                foreach (var session in eventItem.Sessions.OrderBy(s => s.StartTime))
                                {
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(6)
                                        .Text($"{session.StartTime:HH:mm} - {session.EndTime:HH:mm}");
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(6)
                                        .Text(session.Title);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(6)
                                        .Text(session.Speaker);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(6)
                                        .Text(session.Room);
                                }
                            });
                        }
                        else
                        {
                            col.Item().Text("No sessions have been added to this event yet.").Italic();
                        }
                    });
                });
            }).GeneratePdf();
        }
    }
}