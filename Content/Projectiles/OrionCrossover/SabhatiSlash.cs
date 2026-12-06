using BreadLibrary.Core.Graphics.Particles;
using Microsoft.Xna.Framework;
using Talid.Common;
using Talid.Content.Buffs;
using Talid.Content.Particles.Stellar;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.OrionCrossover
{
    public class SabhatiSlash : SpinningSlash
    {
        public int UpDown => (int)Projectile.ai[0];
        public override string Texture => "Talid/Content/Extras/144Slash";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Blending = true;
            themeColor = ColorLib.StellarFireGradient(stellarFireTime);
            DustType = DustID.FireworksRGB;
            DustUsesColor = true;
            DustScale = 0.5f;
        }

        public float stellarFireTime;
        public override bool PreAI()
        {
            stellarFireTime += 0.025f;
            themeColor = ColorLib.StellarFireGradient(stellarFireTime);

            StellarPointGlow Glow = new StellarPointGlow();
            Glow.Initialize(Main.rand.NextVector2FromRectangle(Utils.CenteredRectangle(Projectile.Center, new Vector2(Projectile.width * Projectile.scale, Projectile.height * Projectile.scale))), Projectile.velocity * 0.2f, default, 1f);
            ParticleEngine.BehindProjectiles.Add(Glow);
            return true;
        }

        public override void Rotation()
        {
            if (UpDown == 0)
            {
                Projectile.rotation += 0.8f * Projectile.direction;
            }
            else
            {
                Projectile.rotation -= 0.8f * Projectile.direction;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<DescendantInferno>(), 600);
        }
    }
}