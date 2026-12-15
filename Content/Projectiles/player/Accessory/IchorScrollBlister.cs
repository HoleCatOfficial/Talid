using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.player.Accessory
{
    public class IchorScrollBlister : ModProjectile, IStickyProjectile
    {
        bool IStickyProjectile.IsStickingToTarget { get; set; }

        bool IStickyProjectile.CanStickToTargets => true;

        bool IStickyProjectile.CanBeUnstuck => false;

        int IStickyProjectile.MaxStuckProjectiles => 6;

        bool IStickyProjectile.DealsDamageWhileStuck => false;

        NPC.HitInfo IStickyProjectile.StuckDamageInfo => new NPC.HitInfo();

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;

            Projectile.DamageType = DamageClass.Generic;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 1200;
            Projectile.tileCollide = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.penetrate = -1;
            Projectile.frame = Main.rand.Next(1);
            Projectile.scale = 0.01f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Main.EntitySpriteDraw(DTUtils.CenteredDraw(Projectile, Color.White));
            return false;
        }

        bool free = false;
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, ColorLib.IchorCrystal3.ToVector3());

            if (Projectile.scale < 1f)
            {
                Projectile.scale += 0.05f;
            }

            if (free)
            {
                Projectile.velocity.Y += 1f;
            }
        }

        void IStickyProjectile.DuringStick(NPC target)
        {
            Projectile.ai[0]++;

            if (Projectile.ai[0] > 20)
            {
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.Hitbox.Intersects(Projectile.Hitbox) || proj.Distance(Projectile.Center) <= 10 + (proj.Hitbox.Size().Length()) + (0.4f * target.Hitbox.Size().Length()))
                    {
                        if (proj.type != Projectile.type && proj.DamageType.CountsAsClass<ScepterClass>())
                        {
                            Projectile.Kill();
                        }
                    }
                }
            }

            if (!target.active || target.life <= 0)
            {
                Projectile.Kill();
            }
        }

        void IStickyProjectile.OnStickToTarget(NPC target)
        {

        }

        void IStickyProjectile.OnUnstick(NPC target, Projectile Replacing)
        {
            free = true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(FleshBomb.BombBlow, Projectile.Center);
            for (int i = 0; i < 9; i++)
            {
                Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Main.rand.NextVector2Circular(10f, 10f), ProjectileID.GoldenShowerFriendly, (int)(Projectile.damage), 6, Projectile.owner);
            }
        }
    }
}
