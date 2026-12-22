#nullable enable

using BeatSaberMarkupLanguage;
using System;
using UnityEngine;

namespace Legato.Presentation {
    internal static class SpriteFactory {
        // Calling LoadImage directly can't compile on net48 once the game adds its ReadOnlySpan overloads
        private static readonly Func<Texture2D, byte[], bool> LoadImage = (Func<Texture2D, byte[], bool>)Delegate.CreateDelegate(
            typeof(Func<Texture2D, byte[], bool>),
            typeof(ImageConversion).GetMethod(nameof(ImageConversion.LoadImage), new[] { typeof(Texture2D), typeof(byte[]) })!);

        internal static Sprite Create(byte[] image) {
            Texture2D texture = new Texture2D(2, 2);
            LoadImage(texture, image);
            return Utilities.LoadSpriteFromTexture(texture);
        }

        internal static void Destroy(Sprite sprite) {
            if (sprite == null) {
                return;
            }

            Texture2D texture = sprite.texture;
            UnityEngine.Object.Destroy(sprite);
            if (texture != null) {
                UnityEngine.Object.Destroy(texture);
            }
        }
    }
}
