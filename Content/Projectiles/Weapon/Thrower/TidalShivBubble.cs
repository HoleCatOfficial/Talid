using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Thrower
{
    public class TidalShivBubble : ModProjectile, IHomingProjectile
    {
        bool IHomingProjectile.TracksNPCs => true;

        bool IHomingProjectile.TracksPlayers => false;

        float IHomingProjectile.HomingTurnSpeed => 30;

        bool IHomingProjectile.UsesHomingAcceleration => true;

        float IHomingProjectile.HomingAccelAmount => 1.12f;

        float IHomingProjectile.HomingMaxAccel => 30f;

        float IHomingProjectile.DetectRadius => 700;

        bool IHomingProjectile.CanHome => WaitTimer > 60;

        public override void SetStaticDefaults()
        {

        }

        public int WaitTimer = 0;
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 180;
            Projectile.DamageType = DamageClass.Throwing;
            Projectile.tileCollide = false;
            Projectile.ArmorPenetration = 8;
        }

        int time = 0;
        Vector2 Squish = Vector2.One;
        public override bool PreDraw(ref Color lightColor)
        {
            time++;
            float tX = MathF.Sin((time * 0.1f)) * 0.5f + 0.5f;
            float tY = MathF.Sin(((time * 0.1f)) + 2) * 0.5f + 0.5f;
            float sinX = MathHelper.Lerp(1f, 1.5f, tX);
            float sinY = MathHelper.Lerp(1f, 1.5f, tY);

            Squish = new Vector2(sinX, sinY);

            Asset<Texture2D> Tex = TextureAssets.Projectile[Type];

            Vector2 Pos = Projectile.Center;

            Main.EntitySpriteDraw(Tex.Value, Pos - Main.screenPosition, null, Color.White, 0f, Tex.Value.Size() / 2, Squish * Projectile.scale, SpriteEffects.None, 0f);

            return false;
        }

        public override void AI()
        {
            WaitTimer++;


            Lighting.AddLight(Projectile.Center, Color.Teal.ToVector3());
            Projectile.rotation = 0f;

            if (WaitTimer < 60)
            {
                Projectile.velocity *= 0.95f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {

        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item54, Projectile.Center);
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

        }
    }
}
