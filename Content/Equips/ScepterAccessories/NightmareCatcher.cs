
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Talid.Content.Equips.ScepterAccessories
{
    public class NightmareCatcher : PreHardmodeScroll
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 30;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.ThrownScepterEffects().Add(new NightmareCatcherHands());
        }
    }

    public class NightmareCatcherHands : ThrownScepterEffect
    {
        public override string Name => "InsanityShadows";

        public override void HitNPCEffect(Projectile projectile, NPC target, NPC.HitInfo info)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector2 Outer = target.Center + Main.rand.NextVector2CircularEdge(200, 200);
                Projectile.NewProjectile(projectile.GetSource_OnHit(target), Outer, Outer.DirectionTo(target.Center) * 12f, ProjectileID.InsanityShadowFriendly, projectile.damage, 4, projectile.owner);
            }
        }
    }
}