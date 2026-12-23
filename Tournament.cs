internal sealed record Tournament(
    string Id, string Title, string Game, string Format, DateOnly StartsOn, bool RegistrationOpen, string Rules);

internal static class TournamentData
{
    public static IReadOnlyList<Tournament> All { get; } = Array.AsReadOnly(new Tournament[]
    {
        new("winter-rift", "Winter Rift Open", "League of Legends", "online", new(2027, 2, 6), true, "Команды из пяти игроков. Матчи до двух побед."),
        new("arena-kazan", "Arena Masters Kazan", "Counter-Strike 2", "offline", new(2027, 2, 14), true, "Команды из пяти игроков. Очное участие в Казани."),
        new("tactical-five", "Tactical Five Cup", "Counter-Strike 2", "online", new(2027, 3, 5), false, "Команды из пяти игроков. Группы и плей-офф."),
        new("volga-rocket", "Volga Rocket League Series", "Rocket League", "online", new(2027, 3, 20), true, "Команды из трёх игроков. Стандартный режим 3 на 3."),
    });
}
