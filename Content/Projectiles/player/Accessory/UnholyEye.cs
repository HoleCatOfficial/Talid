using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BreadLibrary.Core.Graphics.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib.Content.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.player.Accessory
{
    public class UnholyEye : ModProjectile
    {
        public int State = 0;
        public int Target => (int)Projectile.ai[0];
        public Player Owner => Main.player[Projectile.owner];

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;

        }

        public override bool? CanHitNPC(NPC target)
        {
            return false;
        }

        float r = 0;
        public override bool PreDraw(ref Color lightColor)
        {
            r += 0.03f;

            for (int i = 0; i < 8; i++)
            {
                Main.EntitySpriteDraw(DTUtils.CenteredDraw(Projectile, ColorLib.Wretched6 with { A = 0 } * 0.2f * Projectile.Opacity) with { position = (Projectile.Center + new Vector2(6f, 0).RotatedBy((r * 1.1f) + (MathHelper.PiOver4 * i))) - Main.screenPosition });
            }
            for (int i = 0; i < 4; i++)
            {
                Main.EntitySpriteDraw(DTUtils.CenteredDraw(Projectile, ColorLib.Wretched4 with { A = 0 } * Projectile.Opacity) with { position = (Projectile.Center + new Vector2(3f, 0).RotatedBy(r + (MathHelper.PiOver2 * i))) - Main.screenPosition });
            }
            Main.EntitySpriteDraw(DTUtils.CenteredDraw(Projectile, ColorLib.Wretched1 with { A = 0 } * Projectile.Opacity) with { });

            Vector2 EyePosition = Projectile.Center + Utils.Vector2FromElipse(Pointing, new Vector2(8, 12));

            Texture2D Pupil = ModContent.Request<Texture2D>(DTAssetLib.ExtrasPath + "/EvilEyePupil").Value;
            Main.EntitySpriteDraw(Pupil, EyePosition - Main.screenPosition, null, ColorLib.Wretched1 with { A = 0 } * Projectile.Opacity, 0f, Pupil.Size() / 2, Projectile.scale, SpriteEffects.None, 0f);

            return false;
        }

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/UnholyEyeSummon"), Projectile.Center);
        }

        Vector2 Pointing;
        public override void AI()
        {
            Projectile.ai[1]++;

            if (Target > 0)
            {
                Pointing = Projectile.Center.DirectionTo(Main.npc[Target].Center);
            }
            else
            {
                Projectile.Kill();
            }

            Projectile.velocity *= 0.94f;

            if (Projectile.ai[1] < 60)
            {
                Projectile.frame = (int)MathHelper.Lerp(0, 2, Projectile.ai[1] / 40f);
            }
            else
            {
                Projectile.frame = 2;
                if (Projectile.ai[1] == 90)
                {
                    SoundEngine.PlaySound(SoundID.Item74 with { PitchVariance = 0.5f, MaxInstances = 0 }, Projectile.Center);

                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Pointing * 5f, ModContent.ProjectileType<UnholyEyeFireball>(), Projectile.damage, 6, Projectile.owner);
                    Projectile.velocity += Pointing * -8f;

                    BloomRingSharp ring = new();
                    ring.Prepare(Projectile.Center, Vector2.Zero, ColorLib.Wretched3, 0.05f, 0.001f, 0.2f, BlendState.Additive);
                    ParticleEngine.Particles.Add(ring);
                }
                if (Projectile.ai[1] > 90)
                {
                    Projectile.Opacity -= 0.05f;
                }
            }
        }
    }
}
