#nullable enable

#if BEAT_SABER_1_29_0 || BEAT_SABER_1_37_1 || BEAT_SABER_1_38_0 || BEAT_SABER_1_40_0 || BEAT_SABER_1_42_0
using System;
using Zenject;

namespace Legato {
    internal static class MenuTransitionsHelperGameModeExtensions {
        internal static void StartStandardLevel(
            this MenuTransitionsHelper menuTransitionsHelper,
            GameMode gameMode,
            in BeatmapKey beatmapKey,
            BeatmapLevel beatmapLevel,
            OverrideEnvironmentSettings? overrideEnvironmentSettings,
            ColorScheme? playerOverrideColorScheme,
            bool playerOverrideLightshowColors,
            GameplayModifiers gameplayModifiers,
            PlayerSpecificSettings playerSpecificSettings,
            PracticeSettings? practiceSettings,
            EnvironmentsListModel environmentsListModel,
            GameplayAdditionalInformation gameplayAdditionalInformation,
            Action? beforeSceneSwitchToGameplayCallback,
            Action<DiContainer>? afterSceneSwitchToGameplayCallback,
            Action<StandardLevelScenesTransitionSetupData, LevelCompletionResults>? levelFinishedCallback,
            Action<StandardLevelScenesTransitionSetupData, LevelCompletionResults>? levelRestartedCallback) =>
            menuTransitionsHelper.StartStandardLevel(
                gameMode.ToString(),
                beatmapKey,
                beatmapLevel,
                overrideEnvironmentSettings!,
                playerOverrideColorScheme!,
                playerOverrideLightshowColors,
                gameplayModifiers,
                playerSpecificSettings,
                practiceSettings!,
                environmentsListModel,
                gameplayAdditionalInformation,
                beforeSceneSwitchToGameplayCallback!,
                afterSceneSwitchToGameplayCallback!,
                levelFinishedCallback!,
                levelRestartedCallback!);
    }
}
#endif
