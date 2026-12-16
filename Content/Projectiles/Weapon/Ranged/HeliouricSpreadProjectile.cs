using BreadLibrary.Core.Graphics.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib.Content.Helpers;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Ranged
{
    public class HeliouricSpreadProjectile : ModProjectile
    {
        public override string Texture => DTUtils.NoTexture;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
            ProjectileID.Sets.TrailingMode[Type] = 3;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;

            Projectile.DamageType = DamageClass.Ranged;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            for (int i = 0; i < Projectile.oldPos.Length; i++)
            {
                float fade = (float)(i) / (float)Projectile.oldPos.Length;
                Color trailColor = ColorLib.Rift;
                float ScaleMult = MathHelper.Lerp(0.8f, 0f, fade);

                Vector2 drawPosition = Projectile.OldCenter()[i] - Main.screenPosition;

                Main.EntitySpriteDraw(DTAssetLib.FeatheredCircle.Value, drawPosition, null, trailColor with { A = 0 }, Projectile.oldRot[i], DTAssetLib.FeatheredCircle.Value.Size() / 2, new Vector2(1.5f, 0.5f) * ScaleMult, SpriteEffects.None, 0);
                //Main.EntitySpriteDraw(DTAssetLib.FeatheredCircle.Value, drawPosition, null, Color.Black, Projectile.oldRot[i], DTAssetLib.FeatheredCircle.Value.Size() / 2, Projectile.scale * 0.6f * ScaleMult, SpriteEffects.None, 0);
            }

            return false;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            for (int i = 0; i < 2; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.FireworksRGB, Projectile.velocity.X * -0.5f, Projectile.velocity.Y * -0.5f, 0, ColorLib.Rift, 1f);
                dust.noGravity = true;
            }
            if (!DTOptimizationsConfig.instance.DisableExcessParticles)
            {
                ElectricArc Arc = new();
                Arc.Create(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), ColorLib.Rift, Main.rand.NextFloat(0.5f, 1f), 0.2f);
                ParticleEngine.ShaderParticles.Add(Arc);
            }
            else
            {
                if (Main.rand.NextBool(20))
                {
                    ElectricArc Arc = new();
                    Arc.Create(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), ColorLib.Rift, Main.rand.NextFloat(0.5f, 1f), 0.2f);
                    ParticleEngine.ShaderParticles.Add(Arc);
                }
            }
        }



        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<HeliouricShock>(), 600);
        }
    }

}