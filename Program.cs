var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var tournaments = TournamentData.All;

app.MapGet("/", () => Results.Content(CatalogPage.Render(tournaments), "text/html; charset=utf-8"));

app.Run();
