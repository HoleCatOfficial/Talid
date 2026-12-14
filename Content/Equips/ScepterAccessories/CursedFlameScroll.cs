using Microsoft.Xna.Framework;
using OpusLib;
using Terraria;
using Terraria.ModLoader;

namespace Talid.Content.Equips.ScepterAccessories
{
    public class CursedFlameScroll : LateHardmodeScroll
    {
        public override void SetStaticDefaults()
        {
            DTUtils.NoUpgradeStack[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 30;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.ThrownScepterEffects().Add(new UnholyEyeEffect());
        }
    }

    public class UnholyEyeEffect : ThrownScepterEffect
    {
        public override string Name => "UnholyEyes";

        public override void HitNPCEffect(Projectile projectile, NPC target, NPC.HitInfo info)
        {
            if (Main.rand.NextBool(3))
            {
                Opus.RadialSpreadProjectile(ModContent.ProjectileType<UnholyEye>(), 3, target.Center, (int)(projectile.damage * 0.2f), 2, 20f, target.whoAmI, offset: Main.rand.NextFloat(MathHelper.TwoPi));
            }
        }
    }
}