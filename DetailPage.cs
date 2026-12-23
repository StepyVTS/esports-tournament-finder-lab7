internal static class DetailPage
{
    public static string Render(Tournament tournament) => CatalogPage.Wrap(tournament.Title, $"""
        <p><a href="/">В каталог</a></p>
        <article>
          <h1>{CatalogPage.Esc(tournament.Title)}</h1>
          <p>{CatalogPage.Esc(tournament.Game)} · {CatalogPage.FormatName(tournament.Format)} · {CatalogPage.DateText(tournament.StartsOn)}</p>
          <h2>Правила участия</h2>
          <p>{CatalogPage.Esc(tournament.Rules)}</p>
          <p>{CatalogPage.RegistrationText(tournament.RegistrationOpen)}</p>
        </article>
        """);

    public static string NotFound() => CatalogPage.Wrap("Турнир не найден", "<h1>Турнир не найден</h1><p><a href='/'>В каталог</a></p>");
}
