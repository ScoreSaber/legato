#nullable enable

namespace Legato {
    internal static class MultiplayerLevelScenesTransitionSetupDataExtensions {
#if BEAT_SABER_1_29_0 || BEAT_SABER_1_37_1 || BEAT_SABER_1_38_0 || BEAT_SABER_1_40_0 || BEAT_SABER_1_42_0
        internal static GameMode GetGameMode(this MultiplayerLevelScenesTransitionSetupData transition) => GameModeParser.Parse(transition.gameMode);
#else
        internal static GameMode GetGameMode(this MultiplayerLevelScenesTransitionSetupData transition) => transition.gameMode;
#endif

#if BEAT_SABER_1_29_0
        internal static BeatmapLevel? GetBeatmapLevel(this MultiplayerLevelScenesTransitionSetupData transition) =>
            transition.previewBeatmapLevel == null ? null : new BeatmapLevel(transition.previewBeatmapLevel);

        internal static BeatmapKey GetBeatmapKey(this MultiplayerLevelScenesTransitionSetupData transition) =>
            new BeatmapKey(transition.difficultyBeatmap);
#else
        internal static BeatmapLevel? GetBeatmapLevel(this MultiplayerLevelScenesTransitionSetupData transition) => transition.beatmapLevel;

        internal static BeatmapKey GetBeatmapKey(this MultiplayerLevelScenesTransitionSetupData transition) => transition.beatmapKey;
#endif
    }
}
