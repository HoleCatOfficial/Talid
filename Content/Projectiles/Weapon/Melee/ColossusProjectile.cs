
using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.Graphics.Pixelation;
using Microsoft.Xna.Framework;
using OpusLib;
using OpusLib.Content.Helpers;
using OpusLib.Content.Particles;
using Talid.Common;
using Talid.Content.Particles;
using Talid.Content.Particles.Orchestrated;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Melee
{
    public class ColossusProjectile : BaseBroadswordProjectileFullSwing
    {
        public SoundStyle Hit = DTAssetLib.SwordSounds.Slam with { PitchVariance = 0.4f, MaxInstances = 0 };

        public override SoundStyle Swing => DTAssetLib.SwordSounds.BigBasicSwing with { Volume = 1.0f, PitchVariance = 0.2f, MaxInstances = 0 };
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 122;
            Projectile.height = 122;
            SweepColor = ColorLib.TenebrisMagenta.Darken(0.5f);
            SweepHighlightColor = ColorLib.TenebrisMagenta;
            SwingSpeed = 0.10f;
            UsesDefaultSweepFX = true;
            SweepScale = 2.9f;
        }
        public override void HitNPCEffects(NPC npc, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(Hit);
            Player player = Main.player[Projectile.owner];
            var ScreenShake = player.GetModPlayer<ScreenshakePlayer>();

            int splatterdir = npc.position.X > Owner.MountedCenter.X ? 1 : -1;
            for (int i = 0; i < 7; i++)
            {
                Spark Spark = new Spark();
                Spark.PrepareSpark(npc.Center, new Vector2(Main.rand.NextFloat(2f, 6f) * splatterdir, 0).RotatedByRandom(0.1f), 0f, ColorLib.TenebrisMagenta, 1f, false, 30, SparkDrawMode.Additive);
                ParticleEngine.BehindProjectiles.Add(Spark);
            }

            ColossusParticle FX = new ColossusParticle();
            FX.Initiate(npc.Center);
            ParticleEngine.ShaderParticles.Add(FX);

            Opus.RadialSpreadProjectileRandom(ModContent.ProjectileType<ColossusStar>(), 2, npc.Center, (int)(Projectile.damage * 0.18f), (int)(Projectile.knockBack * 0.5f), 14f);
            if (hit.Crit)
            {
                ScreenShake.screenshakeMagnitude = 8;
                ScreenShake.screenshakeTimer = 10;
                SoundEngine.PlaySound(DTAssetLib.EnergyWoosh with { PitchVariance = 0.4f });
                for (int t = 0; t < 2; t++)
                {
                    Projectile.NewProjectile(Projectile.GetSource_OnHit(npc), npc.Center, new Vector2(20f * splatterdir, 0).RotatedByRandom(0.1f), ModContent.ProjectileType<GargantuaPhantom>(), (int)(Projectile.damage * 0.17f), 4, Projectile.owner);
                }
            }
            else
            {
                ScreenShake.screenshakeMagnitude = 4;
                ScreenShake.screenshakeTimer = 10;
            }
        }

        public Vector2 swordTip;
        public Line SwordLine;

        public override void ExtraEffects()
        {
            swordTip = Projectile.Center + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * Projectile.scale);

            SwordLine = new Line(Owner.Center, swordTip);

            ScaleMult = 1f;

            Vector2[] Pos = new Vector2[4]
            {
                Projectile.Center + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * (Projectile.scale * 0.80f)),
                Projectile.Center + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * (Projectile.scale * 0.60f)),
                Projectile.Center + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * (Projectile.scale * 0.40f)),
                Projectile.Center + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * (Projectile.scale * 0.20f)),
            };



            Vector2[] positions =
            {
                swordTip,
                Pos[0],
                Pos[1],
                Pos[2],
                Pos[3]
            };

            float[] alpha =
            {
                1f,
                0.8f,
                0.6f,
                0.4f,
                0.2f
            };

            int[] lifetime =
            {
                40,
                35,
                30,
                25,
                10
            };

            if (CurrentState != State.Wait)
            {
                for (int i = 0; i < positions.Length; i++)
                {
                    Fire fire = new Fire();
                    Vector2 RandSpeed = (SwordLine.GetLineRotation - MathHelper.PiOver2).ToRotationVector2().RotatedByRandom(0.2f) * Main.rand.NextFloat(2f, 6f);

                    fire.PrepareFire(
                        positions[Main.rand.Next(positions.Length)],
                        RandSpeed,
                        DTUtils.RandomDirection(2),
                        Main.rand.NextFloat(-0.12f, 0.12f),
                        ColorLib.TenebrisMagenta * 0.5f,
                        1.25f,
                        lifetime[i],
                        FireDrawMode.Additive,
                        PixelLayer.AboveProjectiles);

                    ParticleEngine.BehindProjectiles.Add(fire);
                }
            }
        }
    }
}