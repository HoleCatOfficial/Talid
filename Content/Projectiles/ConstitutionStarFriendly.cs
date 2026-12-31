using System.Linq;
using BreadLibrary.Core.Graphics.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using ReLogic.Content;
using Talid.Common;
using Talid.Common.Interfaces;
using Talid.Content.Buffs;
using Talid.Content.Particles.Stellar;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles
{
    public class ConstitutionStarFriendly : ModProjectile, IHomingProjectile
    {
        public override string Texture => DTUtils.NoTexture;

        public float DelayTimer;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;

            ProjectileID.Sets.TrailCacheLength[Type] = 80;
            ProjectileID.Sets.TrailingMode[Type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;

            Projectile.DamageType = DamageClass.Generic;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.light = 0.5f;
            Projectile.timeLeft = 420;
            Projectile.tileCollide = false;
        }

        public float trailOffset = 0;
        float r = 0;
        public override bool PreDraw(ref Color lightColor)
        {
            trailOffset += 0.04f;
            r += 0.07f;
            SpriteBatch spriteBatch = Main.spriteBatch;

            DTTrail.DrawTrailColormap(spriteBatch, DTAssetLib.ConstitutionStarTrail.Value, Projectile.OldCenter().ToList(), Projectile.oldRot.ToList(), 18, ColorLib.StellarFireColormap, trailOffset);

            for (int i = 0; i < 4; i++)
            {
                Main.EntitySpriteDraw(DTUtils.CenteredTexture(Projectile, DTAssetLib.StarAura.Value, ColorLib.StellarFire4 with { A = 0 }, Projectile.velocity.ToRotation()) with { position = (Projectile.Center + new Vector2(6, 0).RotatedBy((MathHelper.PiOver2 * i) + r)) - Main.screenPosition });
            }

            Main.EntitySpriteDraw(DTUtils.CenteredTexture(Projectile, DTAssetLib.StarAura.Value, ColorLib.StellarFire3 with { A = 0 }, Projectile.velocity.ToRotation()));

            Opus.DrawTextureOnProj(DTAssetLib.ColorlessStar, Projectile, Color.White with { A = 0 } * Projectile.Opacity, true, Projectile.rotation, Projectile.scale, Projectile.scale);

            return false;
        }

        public SoundStyle Chase = new SoundStyle($"Talid/Assets/Audio/ConstitutionBoss/ConstitutionStar/Chase") { PitchVariance = 1f, MaxInstances = 0 };

        public bool Flag1 = false;

        public bool StartKill = false;
     
        bool IHomingProjectile.TracksNPCs => true;

        bool IHomingProjectile.TracksPlayers => false;

        float TSpeed = 4f;
        float IHomingProjectile.HomingTurnSpeed => TSpeed;

        bool IHomingProjectile.UsesHomingAcceleration => true;

        float IHomingProjectile.HomingAccelAmount => 1.04f;

        float IHomingProjectile.HomingMaxAccel => 80f;

        float IHomingProjectile.DetectRadius => 2800;

        bool IHomingProjectile.CanHome => !StartKill && DelayTimer >= 5;

        public override void AI()
        {

            Projectile.ResetExcessTrailPoints();

            DelayTimer++;
            TSpeed += 0.2f;

            if (DelayTimer == 21)
            {
                if (!Flag1)
                {
                    SoundEngine.PlaySound(SoundID.AbigailUpgrade, Projectile.Center);
                    Flag1 = true;
                }
            }

            Projectile.rotation += Projectile.direction * 0.1f;

            Lighting.AddLight(Projectile.Center, ColorLib.StellarFire3.ToVector3() * 0.2f);



            if (!StartKill)
            {
                if (Main.rand.NextBool(3))
                {
                    ConstitutionParticle Particle = new();
                    Particle.Initialize(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Projectile.velocity * 0.15f, 0.6f, 60);
                    ParticleEngine.BehindProjectiles.Add(Particle);
                }



            }

            if (StartKill)
            {

                Projectile.velocity *= 0.97f;
                Projectile.scale *= 0.97f;
                Projectile.Opacity -= 0.01f;
            }
        }

        public override bool? CanHitNPC(NPC target)
        {
            return !StartKill && DelayTimer >= 20 && Projectile.ManualCanHitFriendly(target);
        }


        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<GalantineBurn>(), 600);
        }

        public override void OnKill(int timeLeft)
        {
            if (!StartKill)
            {
                SoundEngine.PlaySound(DTAssetLib.ConstitutionStarKill, Projectile.Center);
                StellarParticleUtils.BloomRing(Projectile.Center, 0.5f, ParticleEngine.BehindProjectiles);
                Dust.NewDust(Projectile.position, Projectile.Hitbox.Width, Projectile.Hitbox.Height, DustID.TintableDustLighted, Main.rand.NextFloat(-1, 1.1f), Main.rand.NextFloat(-1, 1.1f), 0, ColorLib.StellarFireGradientLooping(), 2f);
                DTUtils.ConstitutionStarExplosionEffects(Projectile);
            }
            else
            {
                SoundEngine.PlaySound(new SoundStyle("Talid/Assets/Audio/StarShot") { MaxInstances = 0, PitchVariance = 0.2f }, Projectile.Center);

            }
        }

    }

    public class ConstitutionStarFriendly_NoHoming : ModProjectile
    {
        public override string Texture => DTUtils.NoTexture;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 80;
            ProjectileID.Sets.TrailingMode[Type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;

            Projectile.DamageType = DamageClass.Generic;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.light = 0.5f;
            Projectile.timeLeft = 420;
            Projectile.tileCollide = false;
        }
        public float trailOffset = 0;
        float r = 0;
        public override bool PreDraw(ref Color lightColor)
        {
            trailOffset += 0.04f;
            r += 0.07f;
            SpriteBatch spriteBatch = Main.spriteBatch;

            DTTrail.DrawTrailColormap(spriteBatch, DTAssetLib.ConstitutionStarTrail.Value, Projectile.OldCenter().ToList(), Projectile.oldRot.ToList(), 18, ColorLib.StellarFireColormap, trailOffset);

            for (int i = 0; i < 4; i++)
            {
                Main.EntitySpriteDraw(DTUtils.CenteredTexture(Projectile, DTAssetLib.StarAura.Value, ColorLib.StellarFire4 with { A = 0 }, Projectile.velocity.ToRotation()) with { position = (Projectile.Center + new Vector2(6, 0).RotatedBy((MathHelper.PiOver2 * i) + r)) - Main.screenPosition });
            }

            Main.EntitySpriteDraw(DTUtils.CenteredTexture(Projectile, DTAssetLib.StarAura.Value, ColorLib.StellarFire3 with { A = 0 }, Projectile.velocity.ToRotation()));

            Opus.DrawTextureOnProj(DTAssetLib.ColorlessStar, Projectile, Color.White with { A = 0 } * Projectile.Opacity, true, Projectile.rotation, Projectile.scale, Projectile.scale);

            return false;
        }


        public SoundStyle Chase = new SoundStyle($"Talid/Assets/Audio/ConstitutionBoss/ConstitutionStar/Chase") { PitchVariance = 1f, MaxInstances = 0 };
        public bool StartKill = false;
        public override void AI()
        {
            Projectile.ResetExcessTrailPoints();
            Projectile.rotation += Projectile.direction * 0.1f;

         
            Lighting.AddLight(Projectile.Center, ColorLib.StellarFire3.ToVector3() * 0.2f);

            if (!StartKill)
            {
                if (Main.rand.NextBool(3))
                {
                    ConstitutionParticle Particle = new();
                    Particle.Initialize(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Projectile.velocity * 0.15f, 0.6f, 60);
                    ParticleEngine.BehindProjectiles.Add(Particle);
                }
            }

            if (StartKill)
            {
                Projectile.velocity *= 0.97f;
                Projectile.scale *= 0.97f;
                Projectile.Opacity -= 0.01f;
            }
        }


        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<GalantineBurn>(), 600);
        }

        public override void OnKill(int timeLeft)
        {
            if (!StartKill)
            {
                SoundEngine.PlaySound(DTAssetLib.ConstitutionStarKill, Projectile.Center);
                StellarParticleUtils.BloomRing(Projectile.Center, 0.5f, ParticleEngine.BehindProjectiles);
                Dust.NewDust(Projectile.position, Projectile.Hitbox.Width, Projectile.Hitbox.Height, DustID.TintableDustLighted, Main.rand.NextFloat(-1, 1.1f), Main.rand.NextFloat(-1, 1.1f), 0, ColorLib.StellarFireGradientLooping(), 2f);
                DTUtils.ConstitutionStarExplosionEffects(Projectile);
            }
            else
            {
                SoundEngine.PlaySound(new SoundStyle("Talid/Assets/Audio/StarShot") { MaxInstances = 0, PitchVariance = 0.2f }, Projectile.Center);

            }
        }
    }
}