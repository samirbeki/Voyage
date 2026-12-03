using System.Globalization;
using System.Text;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Voyage.Common.Utilities;
using Voyage.Services.Contracts;
using Voyage.Services.Results;
using Voyage.Web.ViewModels.Packing;
using Voyage.Web.ViewModels.Trips;

namespace Voyage.Services
{
    public class TripPdfService : ITripPdfService
    {
        private const string Navy = "#0B1F3A";
        private const string Accent = "#F4A259";
        private const string Teal = "#2A9D8F";
        private const string Muted = "#6B7280";
        private const string Border = "#E5E7EB";
        private const string Soft = "#F7F8FA";
        private const string Danger = "#DC2626";
        private const string White = "#FFFFFF";
        private const int MaxFileNameLength = 60;

        private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

        private readonly ITripService tripService;
        private readonly IPackingService packingService;

        static TripPdfService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Settings.ThrowOnMissingTextGlyphs = false;
        }

        public TripPdfService(ITripService tripService, IPackingService packingService)
        {
            this.tripService = tripService;
            this.packingService = packingService;
        }

        public async Task<TripPdfFile?> CreateAsync(int tripId, string userId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userId);

            var trip = await tripService.GetDetailsAsync(tripId, userId);

            if (trip == null)
            {
                return null;
            }

            var packing = await packingService.GetListAsync(tripId, userId);

            var content = Document
                .Create(document => document.Page(page => ComposePage(page, trip, packing)))
                .GeneratePdf();

            return new TripPdfFile
            {
                FileName = CreateFileName(trip.Title),
                Content = content
            };
        }

        public static string CreateFileName(string title)
        {
            var builder = new StringBuilder();

            foreach (var symbol in (title ?? string.Empty).Trim().ToLowerInvariant())
            {
                if (char.IsAsciiLetterOrDigit(symbol))
                {
                    builder.Append(symbol);
                }
                else if (builder.Length > 0 && builder[^1] != '-')
                {
                    builder.Append('-');
                }
            }

            var name = builder.ToString().Trim('-');

            if (name.Length > MaxFileNameLength)
            {
                name = name[..MaxFileNameLength].TrimEnd('-');
            }

            return (name.Length == 0 ? "trip" : name) + ".pdf";
        }

        private static void ComposePage(
            PageDescriptor page,
            TripDetailsViewModel trip,
            PackingListViewModel? packing)
        {
            page.Size(PageSizes.A4);
            page.Margin(1.8f, Unit.Centimetre);
            page.PageColor(White);
            page.DefaultTextStyle(style => style.FontSize(10).FontColor(Navy));

            page.Header().Column(header =>
            {
                header.Item().Text("VOYAGE").FontSize(9).Bold().FontColor(Accent);
                header.Item().Text(trip.Title).FontSize(22).Bold();
                header.Item().PaddingTop(2).Text(text =>
                {
                    text.Span($"{FormatDate(trip.StartDate)} – {FormatDate(trip.EndDate)}");
                    text.Span($"  ·  {trip.DaysCount} {(trip.DaysCount == 1 ? "day" : "days")}");
                    text.Span($"  ·  {trip.Status}").FontColor(Teal).SemiBold();
                });
                header.Item().PaddingTop(10).LineHorizontal(1).LineColor(Border);
            });

            page.Content().PaddingTop(14).Column(column =>
            {
                column.Spacing(8);

                if (!string.IsNullOrWhiteSpace(trip.Description))
                {
                    SectionTitle(column, "About this trip");
                    column.Item().Text(trip.Description);
                }

                ComposeDestinations(column, trip);
                ComposeBudget(column, trip);
                ComposeExpenses(column, trip);
                ComposePacking(column, packing);
            });

            page.Footer().Row(row =>
            {
                row.RelativeItem()
                    .Text($"Created with VOYAGE on {FormatDate(DateTime.Today)}")
                    .FontSize(8)
                    .FontColor(Muted);

                row.RelativeItem().AlignRight().Text(text =>
                {
                    text.DefaultTextStyle(style => style.FontSize(8).FontColor(Muted));
                    text.Span("Page ");
                    text.CurrentPageNumber();
                    text.Span(" of ");
                    text.TotalPages();
                });
            });
        }

        private static void ComposeDestinations(ColumnDescriptor column, TripDetailsViewModel trip)
        {
            SectionTitle(column, "Destinations");

            if (!trip.Destinations.Any())
            {
                column.Item().Text("No destinations.").FontColor(Muted);
                return;
            }

            foreach (var destination in trip.Destinations)
            {
                column.Item().Row(row =>
                {
                    row.Spacing(6);
                    row.ConstantItem(6).PaddingTop(4).Height(6).Background(Accent);
                    row.RelativeItem().Text(text =>
                    {
                        text.Span(destination.Name).SemiBold();
                        text.Span($", {destination.Country}").FontColor(Muted);
                    });
                });
            }
        }

        private static void ComposeBudget(ColumnDescriptor column, TripDetailsViewModel trip)
        {
            SectionTitle(column, "Budget");

            column.Item().Background(Soft).Padding(10).Row(row =>
            {
                BudgetCell(row, "Total", trip.Budget);
                BudgetCell(row, "Spent", trip.TotalSpent);
                BudgetCell(row, "Remaining", trip.RemainingBudget);
                BudgetCell(row, "Per day", trip.BudgetPerDay);
            });

            column.Item()
                .Text($"{trip.SpentPercent}% of the budget used")
                .FontSize(9)
                .FontColor(trip.RemainingBudget < 0 ? Danger : Muted);
        }

        private static void ComposeExpenses(ColumnDescriptor column, TripDetailsViewModel trip)
        {
            SectionTitle(column, "Expenses");

            if (!trip.Expenses.Any())
            {
                column.Item().Text("No expenses yet.").FontColor(Muted);
                return;
            }

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(80);
                    columns.RelativeColumn();
                    columns.ConstantColumn(95);
                    columns.ConstantColumn(80);
                });

                table.Header(header =>
                {
                    header.Cell().Element(HeaderCell).Text("Date");
                    header.Cell().Element(HeaderCell).Text("Title");
                    header.Cell().Element(HeaderCell).Text("Category");
                    header.Cell().Element(HeaderCell).AlignRight().Text("Amount");
                });

                foreach (var expense in trip.Expenses.OrderBy(e => e.Date).ThenBy(e => e.Id))
                {
                    table.Cell().Element(BodyCell).Text(FormatDate(expense.Date));
                    table.Cell().Element(BodyCell).Text(expense.Title);
                    table.Cell().Element(BodyCell).Text(expense.Category.GetDisplayName());
                    table.Cell().Element(BodyCell).AlignRight().Text(FormatMoney(expense.Amount));
                }

                table.Cell().ColumnSpan(3).PaddingVertical(5).Text("Total").Bold();
                table.Cell().PaddingVertical(5).AlignRight().Text(FormatMoney(trip.TotalSpent)).Bold();
            });
        }

        private static void ComposePacking(ColumnDescriptor column, PackingListViewModel? packing)
        {
            SectionTitle(column, "Packing list");

            if (packing == null || packing.Progress.Total == 0)
            {
                column.Item().Text("The packing list is empty.").FontColor(Muted);
                return;
            }

            column.Item()
                .Text($"{packing.Progress.Packed} of {packing.Progress.Total} items packed")
                .FontSize(9)
                .FontColor(Muted);

            foreach (var group in packing.Groups.Where(g => g.Items.Any()))
            {
                column.Item().PaddingTop(4).Text(group.Category.GetDisplayName()).SemiBold().FontColor(Teal);

                foreach (var item in group.Items)
                {
                    column.Item().Row(row =>
                    {
                        row.Spacing(8);
                        row.ConstantItem(10)
                            .PaddingTop(1)
                            .Height(10)
                            .Border(1)
                            .BorderColor(Teal)
                            .Background(item.IsPacked ? Teal : White);
                        row.RelativeItem().Text(text =>
                        {
                            text.Span(item.Name);

                            if (item.Quantity > 1)
                            {
                                text.Span($"  ×{item.Quantity}").FontColor(Muted);
                            }
                        });
                    });
                }
            }
        }

        private static void SectionTitle(ColumnDescriptor column, string title)
        {
            column.Item().PaddingTop(8).Text(title).FontSize(13).Bold();
        }

        private static void BudgetCell(RowDescriptor row, string label, decimal amount)
        {
            row.RelativeItem().Column(cell =>
            {
                cell.Item().Text(label).FontSize(8).FontColor(Muted);
                cell.Item().Text(FormatMoney(amount)).FontSize(12).Bold();
            });
        }

        private static IContainer HeaderCell(IContainer container)
        {
            return container
                .BorderBottom(1)
                .BorderColor(Navy)
                .PaddingVertical(5)
                .DefaultTextStyle(style => style.FontSize(9).SemiBold());
        }

        private static IContainer BodyCell(IContainer container)
        {
            return container
                .BorderBottom(1)
                .BorderColor(Border)
                .PaddingVertical(5);
        }

        private static string FormatDate(DateTime date)
        {
            return date.ToString("dd MMM yyyy", Culture);
        }

        private static string FormatMoney(decimal amount)
        {
            return amount.ToString("0.00", Culture) + " €";
        }
    }
}
