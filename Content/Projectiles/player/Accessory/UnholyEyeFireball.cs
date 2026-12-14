using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BreadLibrary.Core.Graphics.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib.Content.Helpers;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.player.Accessory
{
    public class UnholyEyeFireball : ModProjectile
    {
        public override string Texture => DTUtils.NoTexture;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 30;
            ProjectileID.Sets.TrailingMode[Type] = 3;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 4;
        }



        public override bool PreDraw(ref Color lightColor)
        {

            for (int i = 0; i < Projectile.oldPos.Length; i++)
            {
                float fade = (float)(i) / (float)Projectile.oldPos.Length;
                Color trailColor = OpusColorUtils.MultiLerp(fade, ColorLib.WretchedColorMap);
                float ScaleMult = MathHelper.Lerp(0.8f, 0f, fade);

                Vector2 drawPosition = Projectile.OldCenter()[i] - Main.screenPosition;

                Main.EntitySpriteDraw(DTAssetLib.FeatheredCircle.Value, drawPosition, null, trailColor with { A = 0 }, Projectile.oldRot[i], DTAssetLib.FeatheredCircle.Value.Size() / 2, Projectile.scale * ScaleMult, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(DTAssetLib.FeatheredCircle.Value, drawPosition, null, Color.White with { A = 0 }, Projectile.oldRot[i], DTAssetLib.FeatheredCircle.Value.Size() / 2, Projectile.scale * 0.6f * ScaleMult, SpriteEffects.None, 0);
            }



            return false;
        }

        public override void AI()
        {
            Projectile.ResetExcessTrailPoints();


            WretchedPointGlow glow = new();
            glow.Prepare(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(0.1f, 0.1f), 2f);
            ParticleEngine.Particles.Add(glow);

        }

        public override void OnKill(int timeLeft)
        {
            
        }
    }
}
