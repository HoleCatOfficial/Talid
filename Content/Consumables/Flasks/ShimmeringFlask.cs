using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace Talid.Content.Consumables.Flasks
{
    public class ShimmeringFlask : BaseFlask
    {
        public override Color[] DrinkColors => [ColorLib.TenebrisMagenta, ColorLib.TenebrisBeige, ColorLib.TenebrisBlue];

        public override int BuffType => ModContent.BuffType<WeaponImbueShimmeringFlames>();

        public override Vector2 Dimensions => new Vector2(22, 22);

        public override int Rarity => ModContent.RarityType<ShimmeringRarity>();
    }
}
