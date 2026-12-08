using StardewValley;

namespace BetterArtisanGoodIcons.Patches.HUDMessagePatches
{
    /// <summary>Track when a HUD message is being drawn, so the small source icon can fade out with the item instead of disappearing.</summary>
    internal class DrawPatch
    {
        /// <summary>Whether <see cref="HUDMessage.draw"/> is running.</summary>
        internal static bool IsDrawingHudMessage { get; private set; }

        public static void Prefix()
        {
            IsDrawingHudMessage = true;
        }

        public static void Finalizer()
        {
            IsDrawingHudMessage = false;
        }
    }
}
