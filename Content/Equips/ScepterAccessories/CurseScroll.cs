using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Equips.ScepterAccessories
{
    public class CurseScroll : LateHardmodeScroll
    {
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Type, new DrawAnimationVertical(4, 44));
            ItemID.Sets.ItemNoGravity[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 56;
            Item.height = 56;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.ScepterUseEffects().Add(new CurseEffect());
        }
    }

    public class CurseEffect : ScepterUseEffect
    {
        public override string Name => "Curses";

        public override void PrimaryFire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 Velocity, int Type, int Damage, float Knockback)
        {
            if (Main.rand.NextBool(3))
            {
                Projectile.NewProjectile(source, position, Velocity, ModContent.ProjectileType<CurseProjectile>(), Damage, 4, player.whoAmI);
            }
        }
    }
}