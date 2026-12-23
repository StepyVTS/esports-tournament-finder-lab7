using System.Globalization;
using System.Text.Encodings.Web;

internal static class CatalogPage
{
    public static string Render(IReadOnlyList<Tournament> tournaments, SearchFilters filters, string? error = null)
    {
        var query = Esc(filters.Query ?? "");
        var game = Esc(filters.Game ?? "");
        var from = InputDate(filters.From);
        var to = InputDate(filters.To);
        var onlineSelected = filters.Format == "online" ? "selected" : "";
        var offlineSelected = filters.Format == "offline" ? "selected" : "";
        var content = error is not null
            ? $"<p role='alert'>{Esc(error)}</p>"
            : tournaments.Count == 0
                ? "<p>Турниры не найдены. Измените запрос или фильтры.</p>"
                : $"<div class='grid'>{string.Concat(tournaments.Select(Card))}</div>";
    
        return Wrap("Киберспортивные турниры", $$"""
            <h1>Киберспортивные турниры</h1>
            <form method="get" action="/">
              <label>Поиск<input name="q" value="{{query}}" placeholder="Название или игра"></label>
              <label>Игра<input name="game" value="{{game}}" placeholder="Counter-Strike 2"></label>
              <label>Формат<select name="format"><option value="">Все</option><option value="online" {{onlineSelected}}>Онлайн</option><option value="offline" {{offlineSelected}}>Офлайн</option></select></label>
              <label>Дата с<input type="date" name="from" value="{{from}}"></label>
              <label>Дата по<input type="date" name="to" value="{{to}}"></label>
              <button type="submit">Найти</button>
              <a href="/">Сбросить</a>
            </form>
            {{content}}
            """);
    }
    
    private static string InputDate(DateOnly? value) => value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "";

    private static string Card(Tournament tournament) => $"""
        <article>
          <h2>{Esc(tournament.Title)}</h2>
          <p>{Esc(tournament.Game)} · {FormatName(tournament.Format)}</p>
          <p>{DateText(tournament.StartsOn)} · {RegistrationText(tournament.RegistrationOpen)}</p>
          <a href="/tournaments/{Esc(tournament.Id)}">Подробнее</a>
        </article>
        """;

    internal static string DateText(DateOnly value) => value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
    internal static string FormatName(string value) => value == "offline" ? "Офлайн" : "Онлайн";
    internal static string RegistrationText(bool open) => open ? "Регистрация открыта" : "Регистрация закрыта";
    internal static string Esc(string value) => HtmlEncoder.Default.Encode(value);

    internal static string Wrap(string title, string body) => $$"""
        <!doctype html>
        <html lang="ru">
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <title>{{Esc(title)}}</title>
        <style>
          :root { color-scheme: light; font-family: system-ui, sans-serif; color: #172e45; background: #f3f7fa; }
          body { margin: 0; }
          main { max-width: 62rem; margin: auto; padding: 2rem 1rem; }
          h1 { margin: 0 0 1.3rem; }
          h2 { font-size: 1.15rem; margin-top: 0; }
          .grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(min(100%, 16rem), 1fr)); gap: 1rem; }
          article, form { background: white; border: 1px solid #cbd9e5; border-radius: .65rem; padding: 1rem; }
          form { display: flex; flex-wrap: wrap; align-items: end; gap: .75rem; margin-bottom: 1rem; }
          label { display: grid; gap: .3rem; font-size: .9rem; }
          input, select, button { font: inherit; border: 1px solid #8199ad; border-radius: .3rem; padding: .5rem; }
          button { background: #164772; color: white; cursor: pointer; }
          a { color: #164772; }
          [role=alert] { color: #98211b; }
        </style>
        <main>{{body}}</main>
        </html>
        """;
}
