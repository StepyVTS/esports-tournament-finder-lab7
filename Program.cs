var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var tournaments = TournamentData.All;
const string HtmlContentType = "text/html; charset=utf-8";

app.MapGet("/", (string? q, string? game, string? format, string? from, string? to) =>
{
    var validFrom = TryReadDate(from, out var fromDate);
    var validTo = TryReadDate(to, out var toDate);
    var filters = new SearchFilters(q, game, format, fromDate, toDate);
    if (!validFrom || !validTo)
        return Results.Content(CatalogPage.Render([], filters, "Укажите даты в формате ГГГГ-ММ-ДД."), HtmlContentType, statusCode: 400);

    try
    {
        return Results.Content(CatalogPage.Render(TournamentSearch.Find(tournaments, filters), filters), HtmlContentType);
    }
    catch (ArgumentException error)
    {
        return Results.Content(CatalogPage.Render([], filters, error.Message), HtmlContentType, statusCode: 400);
    }
});

app.MapGet("/tournaments/{id}", (string id) =>
{
    var tournament = TournamentDetails.FindById(tournaments, id);
    return tournament is null
        ? Results.Content(DetailPage.NotFound(), HtmlContentType, statusCode: 404)
        : Results.Content(DetailPage.Render(tournament), HtmlContentType);
});

app.Run();

static bool TryReadDate(string? input, out DateOnly? date)
{
    date = null;
    if (string.IsNullOrWhiteSpace(input)) return true;
    if (!DateOnly.TryParseExact(input, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var parsed)) return false;
    date = parsed;
    return true;
}
