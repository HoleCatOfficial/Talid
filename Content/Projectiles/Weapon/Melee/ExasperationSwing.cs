using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.Graphics.Pixelation;
using BreadLibrary.Core.Graphics.Spritebatch;
using BreadLibrary.Core.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Helpers;
using OpusLib.Content.Particles;
using Talid.Common;
using Talid.Content.Buffs;
using Talid.Content.Dusts;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Melee
{

    public class ExasperationSwing : BaseBroadswordProjectile
    {

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 116;
            Projectile.height = 116;
            SweepColor = Color.Black;
            SweepHighlightColor = Color.Indigo;
            SweepScale = 2.2f;
            SwingSpeed = 0.22f;
            Projectile.extraUpdates = 2;

            Glowmask = ModContent.Request<Texture2D>($"{Texture}_Glow");
        }

        public override SoundStyle Swing => DTAssetLib.SwordSounds.MetalAltSwing with { PitchVariance = 0.2f, Pitch = -0.7f, MaxInstances = 0 };

        public override void HitNPCEffects(NPC npc, NPC.HitInfo hit, int damageDone)
        {
            npc.AddBuff(ModContent.BuffType<Withering>(), 300);
            SoundEngine.PlaySound(DTAssetLib.IdriGreatswordSlice(ChildSafety.Disabled) with { MaxInstances = 0, PitchVariance = 0.4f }, npc.Center);
            SoundEngine.PlaySound(DTAssetLib.Impacts.HellWeaponImpact with { MaxInstances = 0, PitchVariance = 0.8f, Volume = 0.5f }, npc.Center);
           // SoundEngine.PlaySound(DTAssetLib.Impacts.MetalImpact with { MaxInstances = 0, Pitch = -0.7f, PitchVariance = 0.4f, Volume = 1f }, npc.Center);

            Projectile.NewProjectile(Projectile.GetSource_OnHit(npc), npc.Center, Vector2.Zero, ModContent.ProjectileType<ShadowExplosion2>(), Projectile.damage / 3, 10, Owner.whoAmI);
        }

        private void DrawSweepFX2()
        {
            SpriteBatch spriteBatch = Main.spriteBatch;
            Player player = Main.player[Projectile.owner];
            var Tex = ModContent.Request<Texture2D>("Talid/Content/Extras/CircularSlash").Value;
            var TexH = ModContent.Request<Texture2D>("Talid/Content/Extras/CircularSlash3Highlight").Value;
            float rOffset = 0f;

            SpriteEffects FX = SpriteEffects.None;

            if (LastSwing == -1)
            {
                if (Projectile.spriteDirection > 0)
                {

                    FX = SpriteEffects.None;
                    rOffset = MathHelper.ToRadians(0f);
                }
                else
                {

                    FX = SpriteEffects.FlipHorizontally;
                    rOffset = MathHelper.ToRadians(135f);
                }
            }
            else
            {
                if (Projectile.spriteDirection > 0)
                {

                    FX = SpriteEffects.FlipHorizontally;
                    rOffset = MathHelper.ToRadians(135f);
                }
                else
                {

                    FX = SpriteEffects.None;
                    rOffset = MathHelper.ToRadians(0f);
                }
            }

            var Cap = spriteBatch.Capture();
            //Cap.TransformMatrix = PixelationSystem.PixelationMatrix;
            spriteBatch.End();
            spriteBatch.Begin(Cap);
            Main.EntitySpriteDraw(Tex, Owner.MountedCenter - Main.screenPosition, null, SweepColor * SweepOpacity, (Projectile.rotation + MathHelper.PiOver4) + rOffset, Tex.Size() / 2, (SweepScale * Projectile.scale) * TungstenEnchantAdjustment, FX);
            Main.EntitySpriteDraw(TexH, Owner.MountedCenter - Main.screenPosition, null, SweepHighlightColor * SweepOpacity, (Projectile.rotation + MathHelper.PiOver4) + rOffset, Tex.Size() / 2, (SweepScale * Projectile.scale) * TungstenEnchantAdjustment, FX);
            spriteBatch.ResetToDefault();
        }
        public override void DrawUnderBlade()
        {
            DrawSweepFX2();
        }
        public override void DrawOverBlade()
        {

        }

        public override void OnStartSwing()
        {

            SoundEngine.PlaySound(DTAssetLib.SwordSounds.StandardSwing with { MaxInstances = 0, PitchVariance = 0.8f, Volume = 0.4f }, Projectile.Center);
            Vector2 tocur = (Main.MouseWorld - Owner.Center);
            tocur.Normalize();
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Owner.Center, tocur * (8 + Owner.GetTotalAttackSpeed(DamageClass.Melee)), ModContent.ProjectileType<ExasperationDart>(), (int)(Projectile.damage * 0.6f), 6, Owner.whoAmI);
        }

        public Vector2 swordTip;
        public Line SwordLine;
        public int Counter = 0;
        public override void ExtraEffects()
        {
            Counter++;




            swordTip = Projectile.Center + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * Projectile.scale);

            Player player = Main.player[Projectile.owner];

            SwordLine = new Line(player.Center, swordTip);
            Vector2[] pt = SwordLine.GetPointsAlongLine(30);
            Vector2[] ppt = pt[15..30];

            for (int i = 0; i < 2; i++)
            {
                //Dust.NewDustPerfect(ppt[Main.rand.Next(15)], ModContent.DustType<ColorableNeonDust>(), SwordLine.GetLineRotation.ToRotationVector2() * 2, 0, Color.DarkMagenta * 0.5f, 3f);
                //PRTLoader.NewParticle(DTUtils.Fire[Main.rand.Next(DTUtils.Fire.Length)], pt[Main.rand.Next(30)], SwordLine.GetLineRotation.ToRotationVector2() * 2, ColorLib.Wretched3, 0.5f, 20, ai2: 2);
            }

            ScaleMult = 1.22f;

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
                    Vector2 RandSpeed = (SwordLine.GetLineRotation + (MathHelper.PiOver2 * LastSwing)).ToRotationVector2().RotatedByRandom(0.2f) * Main.rand.NextFloat(2f, 6f);

                    fire.PrepareFire(
                        positions[Main.rand.Next(positions.Length)],
                        RandSpeed,
                        DTUtils.RandomDirection(2),
                        Main.rand.NextFloat(-0.12f, 0.12f),
                        Color.Black,
                        1.1f,
                        lifetime[i],
                        FireDrawMode.AlphaBlend,
                        PixelLayer.AboveProjectiles);

                    ParticleEngine.BehindProjectiles.Add(fire);
                }
            }

            //SparkEdge(Main.player[Projectile.owner], 1f, Color.DarkMagenta);
        }
    }
}