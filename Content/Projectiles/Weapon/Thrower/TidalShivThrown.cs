using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.Graphics.Pixelation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib.Content.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Thrower
{
    public class TidalShivThrown : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 35;
            ProjectileID.Sets.TrailingMode[Type] = 3;
        }
        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Throwing;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.extraUpdates = 5;
        }

        Vector2 Shake = Vector2.Zero;
        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects Fx = Projectile.direction > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float r = Projectile.direction > 0 ? 0f : MathHelper.PiOver2;

            if (!DeathAnim)
            {
                for (int i = 0; i < Projectile.oldPos.Length; i++)
                {
                    Main.EntitySpriteDraw(TextureAssets.Projectile[Projectile.type].Value, Projectile.OldCenter()[i] - Main.screenPosition, null, Color.Azure with { A = 0 } * 0.3f, Projectile.rotation + r, TextureAssets.Projectile[Projectile.type].Value.Size() / 2, Projectile.scale, Fx, 0);
                }
            }

            Main.EntitySpriteDraw(TextureAssets.Projectile[Projectile.type].Value, (Projectile.Center + Shake) - Main.screenPosition, null, Color.White, Projectile.rotation + r, TextureAssets.Projectile[Projectile.type].Value.Size() / 2, Projectile.scale, Fx, 0);
            return false;
        }

        public float LifeTime => Projectile.ai[0];

        public bool DeathAnim = false;
        public int DeathTime = 0;

        public override void AI()
        {
            Projectile.ai[0] += 1f;

            Projectile.ResetExcessTrailPoints();
            Lighting.AddLight(Projectile.Center, Color.Teal.ToVector3() * 2f);

            if (Projectile.velocity.Length() > 5)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.UltraBrightTorch);
                dust.velocity = Projectile.velocity * 0.5f;
                dust.noGravity = true;
                dust.scale = Main.rand.NextFloat(0.3f, 0.8f);
            }


            if (!DeathAnim)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;

                if (Projectile.ai[0] % 10 == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item86, Projectile.Center);

                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Projectile.velocity * 0.4f, ModContent.ProjectileType<TidalShivBubble>(), Projectile.damage / 2, 4, Projectile.owner);
                }
            }
            else
            {
                Projectile.rotation += (0.1f * Projectile.velocity.Length()) * Projectile.direction;
                Projectile.velocity *= 0.98f;

                
                DeathTime++;

                float amp = MathHelper.Lerp(0f, 1f, (float)DeathTime / 360f);

                Shake = new Vector2(Main.rand.NextFloat(-5f, 5f) * amp);

                if (DeathTime >= 360)
                {
                    Projectile.Kill();
                }

            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {

        }

        public int tileHit = 0;

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            for (int i = 0; i < 5; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.UltraBrightTorch);
                dust.velocity = dust.position.DirectionFrom(Projectile.Center) * Main.rand.NextFloat(1f, 2f);
                dust.noGravity = true;
                dust.scale = Main.rand.NextFloat(0.3f, 0.6f);
            }

            for (int i = 0; i < 3; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.UltraBrightTorch);
                dust.velocity = dust.position.DirectionFrom(Projectile.Center) * Main.rand.NextFloat(2f, 3.6f);
                dust.noGravity = true;
            }

            //SoundEngine.PlaySound(DTAssetLib.Impacts.DarkShatter with {  PitchVariance = 0.7f, MaxInstances = 0, Volume = 0.4f }, Projectile.Center);
            SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/TidalShivBreak"), Projectile.Center);

            Vector2 UseVel = oldVelocity.RotatedByRandom(1f);
            float X = -UseVel.X * 0.4f;
            X = MathHelper.Clamp(X, -80f, 80f);
            float Y = -UseVel.Y * 0.4f;
            Y = MathHelper.Clamp(Y, -40f, 40f);

            Projectile.velocity = new Vector2(X, Y);
            DeathAnim = true;
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            
            SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/TO_Break"), Projectile.Center);


            for (int i = 0; i < 12; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.UltraBrightTorch);
                dust.velocity = dust.position.DirectionFrom(Projectile.Center) * Main.rand.NextFloat(1f, 2f);
                dust.noGravity = true;
                dust.scale = Main.rand.NextFloat(0.3f, 0.6f);
            }

            for (int i = 0; i < 9; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.UltraBrightTorch);
                dust.velocity = dust.position.DirectionFrom(Projectile.Center) * Main.rand.NextFloat(2f, 3.6f);
                dust.noGravity = true;
            }

        }
    }
}
