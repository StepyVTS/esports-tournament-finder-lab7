var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var tournaments = TournamentData.All;

const string HtmlContentType = "text/html; charset=utf-8";
app.MapGet("/", () => Results.Content(CatalogPage.Render(tournaments), HtmlContentType));

app.MapGet("/tournaments/{id}", (string id) =>
{
    var tournament = TournamentDetails.FindById(tournaments, id);
    return tournament is null
        ? Results.Content(DetailPage.NotFound(), HtmlContentType, statusCode: 404)
        : Results.Content(DetailPage.Render(tournament), HtmlContentType);
});

app.Run();
