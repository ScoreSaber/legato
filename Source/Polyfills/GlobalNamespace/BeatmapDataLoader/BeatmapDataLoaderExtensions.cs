#nullable enable

#if BEAT_SABER_1_37_1 || BEAT_SABER_1_38_0 || BEAT_SABER_1_40_0 || BEAT_SABER_1_42_0
using System.Threading.Tasks;

namespace Legato {
    internal static class BeatmapDataLoaderExtensions {
        internal static Task<IReadonlyBeatmapData?> LoadBeatmapDataAsync(
            this BeatmapDataLoader beatmapDataLoader,
            IBeatmapLevelData beatmapLevelData,
            BeatmapKey beatmapKey,
            float startBpm,
            bool loadingForDesignatedEnvironment,
            IEnvironmentInfo? targetEnvironmentInfo,
            IEnvironmentInfo? originalEnvironmentInfo,
            BeatmapLevelDataVersion beatmapLevelDataVersion,
            GameplayModifiers? gameplayModifiers,
            PlayerSpecificSettings? playerSpecificSettings) =>
            beatmapDataLoader.LoadBeatmapDataAsync(
                beatmapLevelData,
                beatmapKey,
                startBpm,
                loadingForDesignatedEnvironment,
                targetEnvironmentInfo,
#if !BEAT_SABER_1_37_1
                originalEnvironmentInfo,
#endif
                beatmapLevelDataVersion,
                gameplayModifiers,
                playerSpecificSettings,
                enableBeatmapDataCaching: false);
    }
}
#endif
