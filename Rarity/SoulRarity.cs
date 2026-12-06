using Microsoft.Xna.Framework;
using Talid.Common;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Rarity
{
    public class SoulRarity : ModRarity
    {
        public override Color RarityColor => ColorLib.Soul3;

        public override int GetPrefixedRarity(int offset, float valueMult)
        {
            if (offset > 0)
            {
                return ItemRarityID.Master;
            }

            return Type;
        }
    }

}