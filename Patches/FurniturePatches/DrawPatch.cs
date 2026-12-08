using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley.ItemTypeDefinitions;
using StardewValley.Objects;
using SObject = StardewValley.Object;

namespace BetterArtisanGoodIcons.Patches.FurniturePatches
{
    /// <summary>Draw the right texture for the object placed on furniture.</summary>
    /// <remarks>
    /// The game draws the furniture itself, so custom furniture textures, seat layers, lamps, etc. keep working.
    /// In <see cref="Furniture.draw"/>, a held <see cref="ColoredObject"/> is drawn via <see cref="SObject.drawInMenu"/>,
    /// which is already patched by <see cref="SObjectPatches.DrawInMenuPatch"/>. Any other held object (e.g. honey) is drawn
    /// directly with its <see cref="ParsedItemData"/> texture and source rect, so this transpiler swaps those two calls.
    /// </remarks>
    internal class DrawPatch
    {
        private static readonly MethodInfo GetTextureMethod = AccessTools.Method(typeof(ParsedItemData), nameof(ParsedItemData.GetTexture));
        private static readonly MethodInfo GetSourceRectMethod = AccessTools.Method(typeof(ParsedItemData), nameof(ParsedItemData.GetSourceRect));

        /// <summary>Whether <see cref="Furniture.draw"/> is running, so objects drawn on furniture can skip the small source icon.</summary>
        internal static bool IsDrawingFurniture { get; private set; }

        public static void Prefix()
        {
            IsDrawingFurniture = true;
        }

        public static void Finalizer()
        {
            IsDrawingFurniture = false;
        }

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            bool inHeldObjectSection = false;

            foreach (CodeInstruction instruction in instructions)
            {
                // everything before the ColoredObject check draws the furniture itself, so leave it alone
                if (!inHeldObjectSection && instruction.opcode == OpCodes.Isinst && (instruction.operand as System.Type) == typeof(ColoredObject))
                    inHeldObjectSection = true;

                if (inHeldObjectSection && instruction.Calls(GetTextureMethod))
                {
                    yield return new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(instruction);
                    yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(DrawPatch), nameof(GetHeldObjectTexture)));
                }
                else if (inHeldObjectSection && instruction.Calls(GetSourceRectMethod))
                {
                    yield return new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(instruction);
                    yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(DrawPatch), nameof(GetHeldObjectSourceRect)));
                }
                else
                    yield return instruction;
            }
        }

        private static Texture2D GetHeldObjectTexture(ParsedItemData data, Furniture furniture)
        {
            return TryGetDrawInfo(furniture, out Texture2D spriteSheet, out _)
                ? spriteSheet
                : data.GetTexture();
        }

        private static Rectangle GetHeldObjectSourceRect(ParsedItemData data, int offset, int? spriteIndex, Furniture furniture)
        {
            return TryGetDrawInfo(furniture, out _, out Rectangle position)
                ? position
                : data.GetSourceRect(offset, spriteIndex);
        }

        private static bool TryGetDrawInfo(Furniture furniture, out Texture2D spriteSheet, out Rectangle position)
        {
            spriteSheet = null;
            position = Rectangle.Empty;
            return furniture.heldObject.Value is SObject heldObject and not Furniture
                && ArtisanGoodsManager.GetDrawInfo(heldObject, out spriteSheet, out position, out _);
        }
    }
}
