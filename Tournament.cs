internal sealed record Tournament(
    string Id, string Title, string Game, string Format, DateOnly StartsOn, bool RegistrationOpen);

internal static class TournamentData
{
    public static IReadOnlyList<Tournament> All { get; } = Array.AsReadOnly(new Tournament[]
    {
        new("winter-rift", "Winter Rift Open", "League of Legends", "online", new(2027, 2, 6), true),
        new("arena-kazan", "Arena Masters Kazan", "Counter-Strike 2", "offline", new(2027, 2, 14), true),
        new("tactical-five", "Tactical Five Cup", "Counter-Strike 2", "online", new(2027, 3, 5), false),
        new("volga-rocket", "Volga Rocket League Series", "Rocket League", "online", new(2027, 3, 20), true),
    });
}
