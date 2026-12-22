using BreadLibrary.Core.Graphics.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Helpers;
using OpusLib.Content.Particles;
using Talid.Common;
using Talid.Content.Dusts;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Melee
{

    public class DarkFireSwordSwing : BaseBroadswordProjectile
    {

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 96;
            Projectile.height = 96;
            UsesDefaultSweepFX = true;
            UsesFireSweepFX = true;
            SweepHighlightColor = Color.Magenta;
            SweepColor = Color.Indigo;
            SwingSpeed = 0.17f;
            SweepScale = 2f;

            Glowmask = ModContent.Request<Texture2D>($"{Texture}_Glow");
        }

        public override SoundStyle Swing => DTAssetLib.SwordSounds.StandardSwing with { PitchVariance = 0.2f };

        public override void HitNPCEffects(NPC npc, NPC.HitInfo hit, int damageDone)
        {
            npc.AddBuff(BuffID.ShadowFlame, 300);
            SoundEngine.PlaySound(DTAssetLib.IdriGreatswordSlice(ChildSafety.Disabled) with { MaxInstances = 0, PitchVariance = 0.4f }, npc.Center);
        }

        private void DrawSweepFX2()
        {
            
        }
        public override void DrawUnderBlade()
        {
            DrawSweepFX2();
        }
        public override void DrawOverBlade()
        {

        }

        public Vector2 swordTip;
        public Line SwordLine;
        public override void ExtraEffects()
        {
            swordTip = Projectile.Center + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * Projectile.scale);

            Player player = Main.player[Projectile.owner];

            SwordLine = new Line(player.Center, swordTip);
            Vector2[] pt = SwordLine.GetPointsAlongLine(30);
            Vector2[] ppt = pt[15..30];

            if (CurrentState != State.Wait)
            {
                Lighting.AddLight(Projectile.Center, Color.Magenta.ToVector3());
                Lighting.AddLight(swordTip, Color.Magenta.ToVector3());
                if (Main.rand.NextBool())
                {
                    LerpingFire fire = new();
                    fire.PrepareFire(ppt[Main.rand.Next(15)], (SwordLine.GetLineRotation.ToRotationVector2() * 2).RotatedBy(((MathHelper.PiOver2 + 2) * LastSwing) * Projectile.direction), LastSwing * -Projectile.direction, Main.rand.NextFloat(0.2f, 0.4f), [Color.LightPink, Color.Magenta, Color.Purple, Color.Indigo, Color.Blue], 1f * Projectile.scale, 30, FireDrawMode.Additive);
                    ParticleEngine.BehindProjectiles.Add(fire);
                }

                LerpingFire fire2 = new();
                fire2.PrepareFire(ppt[Main.rand.Next(15)], (SwordLine.GetLineRotation.ToRotationVector2() * 2).RotatedBy(((MathHelper.PiOver2 + 2) * LastSwing) * Projectile.direction), LastSwing * -Projectile.direction, Main.rand.NextFloat(0.2f, 0.4f), [Color.LightPink, Color.Magenta, Color.Purple, Color.Indigo, Color.Blue], 0.5f * Projectile.scale, 20, FireDrawMode.Additive);
                ParticleEngine.BehindProjectiles.Add(fire2);
            }

            ScaleMult = 1.15f;

            //SparkEdge(Main.player[Projectile.owner], 1f, ColorLib.Wretched3);
        }
    }
}