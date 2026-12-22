#nullable enable

namespace Legato {
    internal static class PlayerDataExtensions {
        internal static void SetLastSelectedBeatmapCharacteristic(this PlayerData playerData, in BeatmapKey beatmapKey) {
#if BEAT_SABER_1_29_0 || BEAT_SABER_1_37_1 || BEAT_SABER_1_38_0 || BEAT_SABER_1_40_0 || BEAT_SABER_1_42_0
            if (beatmapKey.beatmapCharacteristic != null) {
                playerData.SetLastSelectedBeatmapCharacteristic(beatmapKey.beatmapCharacteristic);
            }
#else
            playerData.SetLastSelectedBeatmapCharacteristic(beatmapKey.characteristic);
#endif
        }
    }
}
