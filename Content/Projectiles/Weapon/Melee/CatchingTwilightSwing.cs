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
using Talid.Content.Dusts;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.Content.Projectiles.EffectVisual;

namespace Talid.Content.Projectiles.Weapon.Melee
{

    public class CatchingTwilightSwing : BaseBroadswordProjectile
    {
        public override void SetStaticDefaultsExtra()
        {
            Main.projFrames[Type] = 5;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 104;
            Projectile.height = 104;
            SweepScale = 2f;
            SweepHighlightColor = Color.Magenta; 
            SweepColor = Color.Indigo;
            SwingSpeed = 0.2f;
            //SwingSpeed = 0.001f;

            Glowmask = ModContent.Request<Texture2D>($"{Texture}_Glow");
        }

        public override SoundStyle Swing => DTAssetLib.SwordSounds.StandardSwing with { PitchVariance = 0.2f, Pitch = -0.3f };

        public override void HitNPCEffects(NPC npc, NPC.HitInfo hit, int damageDone)
        {
            npc.AddBuff(BuffID.ShadowFlame, 300);
            SoundEngine.PlaySound(DTAssetLib.IdriGreatswordSlice(ChildSafety.Disabled) with { MaxInstances = 0, PitchVariance = 0.4f }, npc.Center);
            SoundEngine.PlaySound(DTAssetLib.Impacts.Malevolence with { MaxInstances = 0, PitchVariance = 0.4f }, npc.Center);
            if (hit.Crit)
            {
                Projectile.NewProjectile(Projectile.GetSource_OnHit(npc), npc.Center, Vector2.Zero, ModContent.ProjectileType<ShadowExplosion>(), Projectile.damage, 10, Owner.whoAmI);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var Texture = TextureAssets.Projectile[Type].Value;
            DrawInfo = new BroadswordDrawInformation() { Origin = origin, Offset = rotationOffset, SpriteEffects = effects };

            if (Projectile.frameCounter++ % 5 == 0)
            {
                Projectile.frame++;
                if (Projectile.frame > 4)
                {
                    Projectile.frame = 0;
                }
            }

            int frameHeight = Texture.Height / Main.projFrames[Type];
            Rectangle frame = new Rectangle(
                0,
                frameHeight * Projectile.frame,
                Texture.Width,
                frameHeight
            );

            if (LastSwing == -1)
            {
                if (Projectile.spriteDirection > 0)
                {
                    origin = new Vector2(0f, frameHeight);
                    effects = SpriteEffects.None;
                    rotationOffset = MathHelper.ToRadians(45f);
                }
                else
                {
                    origin = new Vector2(Texture.Width, frameHeight);
                    effects = SpriteEffects.FlipHorizontally;
                    rotationOffset = MathHelper.ToRadians(135f);
                }
            }
            else
            {
                if (Projectile.spriteDirection > 0)
                {
                    origin = new Vector2(Texture.Width, frameHeight);
                    effects = SpriteEffects.FlipHorizontally;
                    rotationOffset = MathHelper.ToRadians(135f);
                }
                else
                {
                    origin = new Vector2(0f, frameHeight);
                    effects = SpriteEffects.None;
                    rotationOffset = MathHelper.ToRadians(45f);
                }
            }

            DrawUnderBlade();

            Main.EntitySpriteDraw(Texture, Projectile.Center - Main.screenPosition, frame, Projectile.GetAlpha(lightColor) * Projectile.Opacity, (Projectile.rotation + DrawInfo.Offset) + RotationManualOffset, origin, Projectile.scale * TungstenEnchantAdjustment, DrawInfo.SpriteEffects, 0);
            if (Glowmask != null)
            {
                Main.EntitySpriteDraw(Glowmask.Value, Projectile.Center - Main.screenPosition, frame, Color.White * Projectile.Opacity, (Projectile.rotation + DrawInfo.Offset) + RotationManualOffset, origin, Projectile.scale * TungstenEnchantAdjustment, DrawInfo.SpriteEffects, 0);
            }

            DrawOverBlade();

            return false;
        }

        float rOffset = 0f;

        SpriteEffects FX = SpriteEffects.None;

        private void DrawSweepFX2()
        {
            SpriteBatch spriteBatch = Main.spriteBatch;

            Tex = ModContent.Request<Texture2D>("Talid/Content/Extras/CircularSlash").Value;
            TexH = ModContent.Request<Texture2D>("Talid/Content/Extras/CircularSlash3Highlight").Value;

            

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

            float Rot = Projectile.spriteDirection == 1 ? (Projectile.rotation + DrawInfo.Offset) + (-MathHelper.PiOver4 * LastSwing) : (Projectile.rotation + DrawInfo.Offset) + (MathHelper.PiOver4 * LastSwing);

            /*
            var Cap = spriteBatch.Capture();
            Cap.TransformMatrix = PixelationSystem.PixelationMatrix;
            spriteBatch.End();
            spriteBatch.Begin(Cap);
            */
            Main.EntitySpriteDraw(Tex, Owner.MountedCenter - Main.screenPosition, null, SweepColor with { A = 0 } * SweepOpacity, Rot, Tex.Size() / 2, (SweepScale * Projectile.scale) * TungstenEnchantAdjustment, DrawInfo.SpriteEffects);
            Main.EntitySpriteDraw(TexH, Owner.MountedCenter - Main.screenPosition, null, SweepHighlightColor with { A = 0 } * SweepOpacity, Rot, Tex.Size() / 2, (SweepScale * Projectile.scale) * TungstenEnchantAdjustment, DrawInfo.SpriteEffects);
            //spriteBatch.ResetToDefault();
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
            Vector2 tocur = (Main.MouseWorld - Owner.Center);
            tocur.Normalize();
            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Owner.Center, tocur * (8 + Owner.GetTotalAttackSpeed(DamageClass.Melee)), ModContent.ProjectileType<DarkFireSpirit>(), (int)(Projectile.damage * 0.6f), 6, Owner.whoAmI);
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