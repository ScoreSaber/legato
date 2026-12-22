#nullable enable

using BeatSaberMarkupLanguage;
using System.Linq;
using UnityEngine;

namespace Legato.Presentation {
    internal static class ButtonClickSound {
#if BEAT_SABER_1_29_0 || BEAT_SABER_1_37_1 || BEAT_SABER_1_38_0 || BEAT_SABER_1_40_0 || BEAT_SABER_1_42_0
        internal static void Play() {
            if (BeatSaberUI.BasicUIAudioManager != null) {
                BeatSaberUI.BasicUIAudioManager.HandleButtonClickEvent();
            }
        }
#else
        private static Signal? _buttonWasPressed;

        internal static void Play() {
            if (_buttonWasPressed == null) {
                _buttonWasPressed = UnityEngine.Resources.FindObjectsOfTypeAll<Signal>().FirstOrDefault(signal => signal.name == "UIButtonWasPressed");
            }
            if (_buttonWasPressed != null) {
                _buttonWasPressed.Raise();
            }
        }
#endif
    }
}
