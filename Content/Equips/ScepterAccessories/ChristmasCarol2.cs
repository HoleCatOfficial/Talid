using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Talid.Content.Equips.ScepterAccessories
{
    public class ChristmasCarol2 : LateHardmodeScroll
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 32;
            Item.height = 30;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.ScepterUseEffects().Add(new ScepterOrnaments());
        }
    }

    public class ScepterOrnaments : ScepterUseEffect
    {
        public override string Name => "ScepterOrnaments";
        public override void SecondaryFire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 Velocity, int Type, int Damage, float Knockback)
        {
            for (int i = 0; i < 5; i++)
            {
                Projectile.NewProjectile(source, position, Velocity.RotatedByRandom(0.3f) * Main.rand.NextFloat(0.5f, 1f), ModContent.ProjectileType<ChristmasOrnament>(), (int)(Damage * 0.6f), 6, player.whoAmI);
            }
        }
    }
}