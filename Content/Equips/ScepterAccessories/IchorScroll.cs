using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Equips.ScepterAccessories
{
    public class IchorScroll : LateHardmodeScroll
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
            player.ThrownScepterEffects().Add(new IchorScrollBlisterEffect());
        }
    }

    public class IchorScrollBlisterEffect : ThrownScepterEffect
    {
        public override string Name => "IchorScrollBlisters";

        public override void HitNPCEffect(Projectile projectile, NPC target, NPC.HitInfo info)
        {
            if (Main.player[projectile.owner].ownedProjectileCounts[ModContent.ProjectileType<IchorScrollBlister>()] < 1)
            {
                SoundEngine.PlaySound(SoundID.Item81, target.Center);
                for (int i = 0; i < 4; i++)
                {
                    Projectile.NewProjectile(projectile.GetSource_OnHit(target), Main.rand.NextVector2FromRectangle(target.Hitbox), Vector2.Zero, ModContent.ProjectileType<IchorScrollBlister>(), (int)(projectile.damage * 0.5f), 0, projectile.owner);
                }
            }
        }
    }
}