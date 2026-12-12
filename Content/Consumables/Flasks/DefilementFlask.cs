using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace Talid.Content.Consumables.Flasks
{
    public class DefilementFlask : BaseFlask
    {
        public override Color[] DrinkColors => ColorLib.WretchedColorMap;

        public override int BuffType => ModContent.BuffType<WeaponImbueDefilement>();

        public override Vector2 Dimensions => new Vector2(22, 22);

        public override int Rarity => ModContent.RarityType<WretchedRarity>();
    }
}
