#nullable enable

#if BEAT_SABER_1_29_0 || BEAT_SABER_1_37_1 || BEAT_SABER_1_38_0 || BEAT_SABER_1_40_0 || BEAT_SABER_1_42_0
internal enum GameMode {
    Solo,
    Practice,
    Multiplayer,
    Campaign,
    Party,
    Development
}

namespace Legato {
    internal static class GameModeParser {
        internal static GameMode Parse(string? gameMode) =>
            System.Enum.TryParse(gameMode, out GameMode parsed) ? parsed : GameMode.Development;
    }
}
#endif
