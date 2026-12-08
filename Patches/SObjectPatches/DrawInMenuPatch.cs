using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.ItemTypeDefinitions;
using System;
using SObject = StardewValley.Object;

namespace BetterArtisanGoodIcons.Patches.SObjectPatches
{
    internal class DrawInMenuPatch
    {
        /// <summary>Draw the correct texture based on <see cref="SObject.preservedParentSheetIndex"/> or <see cref="SObject.Name"/>.</summary>
        public static bool Prefix(SObject __instance, SpriteBatch spriteBatch, Vector2 location, float scaleSize, float transparency, float layerDepth, StackDrawType drawStackNumber, bool drawShadow)
        {
            if (!ArtisanGoodsManager.GetDrawInfo(__instance, out Texture2D spriteSheet, out Rectangle position, out Rectangle iconPosition))
                return true;

            // e.g. furniture draws its own shadow under held objects and passes drawShadow = false
            if (drawShadow)
                spriteBatch.Draw(Game1.shadowTexture, location + new Vector2(Game1.tileSize / 2, Game1.tileSize * 3 / 4), new Microsoft.Xna.Framework.Rectangle?(Game1.shadowTexture.Bounds), Color.White * 0.5f, 0.0f, new Vector2(Game1.shadowTexture.Bounds.Center.X, Game1.shadowTexture.Bounds.Center.Y), 3f, SpriteEffects.None, layerDepth - 0.0001f);

            spriteBatch.Draw(spriteSheet, location + new Vector2((int)(Game1.tileSize / 2 * (double)scaleSize), (int)(Game1.tileSize / 2 * (double)scaleSize)), new Microsoft.Xna.Framework.Rectangle?(position), Color.White * transparency, 0.0f, new Vector2(8f, 8f) * scaleSize, Game1.pixelZoom * scaleSize, SpriteEffects.None, layerDepth);

            //By popular demand, don't show icons near the mouse cursor, which are drawn with lowered transparency.
            //Objects placed on furniture shouldn't show the icon either.
            //HUD messages fade out by lowering the transparency, so keep the icon there and let it fade with the item.
            bool showIcon = (transparency >= 1 || HUDMessagePatches.DrawPatch.IsDrawingHudMessage) && !FurniturePatches.DrawPatch.IsDrawingFurniture;
            if (showIcon && iconPosition != Rectangle.Empty) {
                ParsedItemData source = ItemRegistry.GetDataOrErrorItem("(O)" + __instance.preservedParentSheetIndex.Value);

                //Keep the icon at the same spot relative to the main sprite at any scale (e.g. while a HUD message pops in).
                //The main sprite is drawn at location + 32 * scaleSize with origin (8, 8) * scaleSize and scale 4 * scaleSize,
                //so its top-left corner is location + 32 * scaleSize - 32 * scaleSize^2.
                Vector2 mainTopLeft = location + new Vector2(Game1.tileSize / 2 * scaleSize - Game1.tileSize / 2 * scaleSize * scaleSize);
                //The icon sits 4 pixels right of and below the main sprite's top-left corner at scaleSize = 1.
                Vector2 iconOffset = new Vector2(4f) * scaleSize;
                spriteBatch.Draw(source.GetTexture(), mainTopLeft + iconOffset, new Microsoft.Xna.Framework.Rectangle?(iconPosition), Color.White * transparency, 0.0f, Vector2.Zero, (3f / 2f) * scaleSize, SpriteEffects.None, layerDepth);
            }
            // same rules as the game's Item.DrawMenuIcons: Draw shows stacks above 1, Draw_OneInclusive also shows a stack of 1
            bool shouldDrawStackNumber =
                ((drawStackNumber == StackDrawType.Draw && __instance.maximumStackSize() > 1 && __instance.Stack > 1) || drawStackNumber == StackDrawType.Draw_OneInclusive)
                && scaleSize > 0.3 && __instance.Stack != int.MaxValue;
            if (shouldDrawStackNumber)
                Utility.drawTinyDigits(__instance.Stack, spriteBatch, location + new Vector2(Game1.tileSize - Utility.getWidthOfTinyDigitString(__instance.Stack, 3f * scaleSize) + 3f * scaleSize, (float)(Game1.tileSize - 18.0 * scaleSize + 2.0)), 3f * scaleSize, 1f, Color.White);
            if (drawStackNumber != StackDrawType.Hide && __instance.Quality > 0)
            {
                float num = __instance.Quality < 4 ? 0.0f : (float)((Math.Cos(Game1.currentGameTime.TotalGameTime.Milliseconds * Math.PI / 512.0) + 1.0) * 0.0500000007450581);
                spriteBatch.Draw(Game1.mouseCursors, location + new Vector2(12f, Game1.tileSize - 12 + num), new Microsoft.Xna.Framework.Rectangle?(__instance.Quality < 4 ? new Rectangle(338 + (__instance.Quality - 1) * 8, 400, 8, 8) : new Rectangle(346, 392, 8, 8)), Color.White * transparency, 0.0f, new Vector2(4f, 4f), (float)(3.0 * scaleSize * (1.0 + num)), SpriteEffects.None, layerDepth);
            }
            if (__instance.Category == -22 && __instance.scale.Y < 1.0)
                spriteBatch.Draw(Game1.staminaRect, new Rectangle((int)location.X, (int)(location.Y + (Game1.tileSize - 2 * Game1.pixelZoom) * (double)scaleSize), (int)(Game1.tileSize * (double)scaleSize * __instance.scale.Y), (int)((2 * Game1.pixelZoom) * (double)scaleSize)), Utility.getRedToGreenLerpColor(__instance.scale.Y));

            return false;
        }
    }
}