using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.Graphics.Pixelation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Helpers;
using OpusLib.Content.Particles;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Melee
{
    public class ExasperationDart : ModProjectile
    {

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
            ProjectileID.Sets.TrailingMode[Type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;

            Projectile.DamageType = DamageClass.Generic;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D T = TextureAssets.Projectile[Type].Value;

            Vector2 drawOrigin = new Vector2(T.Width * 0.5f, T.Height * 0.5f);

            SpriteBatch spriteBatch = Main.spriteBatch;

            Main.EntitySpriteDraw(T, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0f);

            Opus.StartSpriteBatchWithBlending(spriteBatch, BlendState.Additive, SpriteSortMode.Immediate);

            Opus.DrawGlowOnProj(Projectile, Color.DarkMagenta, true);


            for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
            {
                Vector2 drawPos = (Projectile.oldPos[k] - Main.screenPosition) + Projectile.Size / 2;
                Color color = Color.White * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw(T, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }


            Opus.ReturnToDefaultDrawing(spriteBatch);



            return false;
        }


        float amp = 0f;
        public override void AI()
        {
            if (Projectile.ai[0]++ > 15)
            {
                if (amp < 0.2f)
                {
                    amp += 0.01f;
                }
            }
            Projectile.velocity = Projectile.velocity.RotatedBy(Opus.Sine(-amp, amp, 0.5f));
            Projectile.rotation = (Projectile.velocity.ToRotation()) + MathHelper.PiOver4;

            Lighting.AddLight(Projectile.Center, Color.DarkMagenta.ToVector3() * 0.2f);

            Fire fire = new Fire();
  

            fire.PrepareFire(Projectile.Center, Projectile.velocity * 0.1f, DTUtils.RandomDirection(2), Main.rand.NextFloat(-0.12f, 0.12f), Color.Black, 0.8f, 30, FireDrawMode.AlphaBlend, PixelLayer.AboveProjectiles);

            ParticleEngine.BehindProjectiles.Add(fire);

        }

        public override void OnKill(int timeLeft)
        {
            Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<ShadowExplosion>(), Projectile.damage / 2, 10, Projectile.owner);
        }
    }
}