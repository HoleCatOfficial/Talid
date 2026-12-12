using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Rarity
{
    public class ShimmeringRarity : ModRarity
    {
        public override Color RarityColor => ColorLib.TenebrisGradient; // Change color as needed

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            if (offset > 0)
            {
                return ItemRarityID.Lime; // Upgrade to next rarity if necessary
            }

            return Type; // No lower tier, so return itself
        }
    }

}