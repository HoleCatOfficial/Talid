using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Talid.Content.Equips.ScepterAccessories
{
    public class FrigidScroll : PreHardmodeScroll
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 30;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.ScepterUseEffects().Add(new FrigidTridents());
        }

    }

    public class FrigidTridents : ScepterUseEffect
    {
        public override string Name => "FrigidTridents";

        public override void SecondaryFire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 Velocity, int Type, int Damage, float Knockback)
        {
            if (Main.rand.NextBool(3))
            {
                for (int i = 0; i < 3; i++)
                {
                    Projectile.NewProjectile(source, position + Main.rand.NextVector2Circular(9, 9), Velocity.RotatedByRandom(0.7f) * 1.8f, ModContent.ProjectileType<FrigidScrollTrident>(), Damage / 3, 4, player.whoAmI);
                }
            }
        }
    }
}