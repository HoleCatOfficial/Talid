using System.Linq;
using BreadLibrary.Core.Graphics.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Boss.TenebrousConstruct
{
    public class DarkEnergyOrb : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;

            ProjectileID.Sets.TrailCacheLength[Type] = 160;
            ProjectileID.Sets.TrailingMode[Type] = 3;
            DTUtils.OwnedByBossNPC[Type] = ModContent.NPCType<Entities.TenebrousConstruct>();
        }
        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 38;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.light = 1f;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.Opacity = 0f;
        }

        float ro = 0;
        public override bool PreDraw(ref Color lightColor)
        {
            ro += 0.08f;
            DTTrail.DrawTrail(Main.spriteBatch, DTAssetLib.Streak(14).Value, Projectile.OldCenter().ToList(), Projectile.oldRot.ToList(), 15, ColorLib.TenebrisGradient * Projectile.Opacity, ro);


            Opus.DrawTextureOnProj(DTAssetLib.FeatheredCircle, Projectile, ColorLib.TenebrisGradient with { A = 0 }, false, 0f, Opus.Sine(1.3f, 1f, 0.1f), Opus.Sine(1f, 1.3f, 0.1f));

            Main.EntitySpriteDraw(DTUtils.CenteredDraw(Projectile, ColorLib.TenebrisGradient));

            Main.EntitySpriteDraw(DTUtils.CenteredDraw(Projectile, Color.White with { A = 0 }) with { scale = new Vector2(Opus.Sine(1.3f, 1f, 0.1f), Opus.Sine(1f, 1.3f, 0.1f)) });

            return false;
        }

        private void AnimateProjectile()
        {
            if (++Projectile.frameCounter >= 8)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Projectile.type])
                {
                    Projectile.frame = 0;
                }
            }
        }

        public override bool CanHitPlayer(Player target)
        {
            return Projectile.ai[0] >= 180;
        }

        public void DustSpawn1()
        {
            Vector2 Pos1 = Projectile.Center + new Vector2(0, -12).RotatedBy(Projectile.velocity.ToRotation());
            Vector2 Pos2 = Projectile.Center + new Vector2(0, 12).RotatedBy(Projectile.velocity.ToRotation());

            Vector2 DustPos = Opus.Sine(Pos1, Pos2, 0.05f);

            StarParticle Star = new();
            Star.Initialize(DustPos, Vector2.Zero, ColorLib.TenebrisGradient, 0.4f);
            ParticleEngine.BehindProjectiles.Add(Star);
        }

        public void DustSpawn2()
        {
            Vector2 Pos1 = Projectile.Center + new Vector2(0, 12).RotatedBy(Projectile.velocity.ToRotation());
            Vector2 Pos2 = Projectile.Center + new Vector2(0, -12).RotatedBy(Projectile.velocity.ToRotation());

            Vector2 DustPos = Opus.Sine(Pos1, Pos2, 0.05f);

            StarParticle Star = new();
            Star.Initialize(DustPos, Vector2.Zero, ColorLib.TenebrisGradient, 0.4f);
            ParticleEngine.BehindProjectiles.Add(Star);
        }
        public override void AI()
        {
            Projectile.ResetExcessTrailPoints();
            AnimateProjectile();



            Projectile.ai[0]++;

            if (Projectile.ai[0] % 5 == 0)
            {
                DustSpawn1();
                DustSpawn2();
            }

            if (Projectile.ai[0] > 180)
            {

            }
            else
            {
                Projectile.Opacity = MathHelper.Lerp(0f, 1f, Projectile.ai[0] / 180f);
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(DTAssetLib.Zap with { MaxInstances = 0, PitchVariance = 0.2f }, Projectile.Center);

            BloomRingSharp ring = new();
            ring.Prepare(Projectile.Center, Vector2.Zero, ColorLib.TenebrisGradient, 0.05f, 0.001f, 1f, BlendState.Additive);
            ParticleEngine.BehindProjectiles.Add(ring);

        }
    }
}