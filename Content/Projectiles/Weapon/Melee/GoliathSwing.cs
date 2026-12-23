using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.ScreenShake;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib.Content.Helpers;
using Talid.Common;
using Talid.Content.Particles;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Melee
{

    public class GoliathSwing : BaseBroadswordProjectile
    {

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 74;
            Projectile.height = 74;
            UsesDefaultSweepFX = true;
            SweepScale = 1.4f;
            SweepColor = Color.Navy;
            SweepHighlightColor = Color.White;
            WaitTimeMultiplier = 0.3f;
            SwingSpeed = 0.3f;

            Glowmask = ModContent.Request<Texture2D>($"{Texture}");
        }

        public override SoundStyle Swing => DTAssetLib.SwordSounds.MetalAltSwing with { Pitch = LastSwing == -1 ? 1.2f : 0.5f, PitchVariance = 0.3f, MaxInstances = 0 };

        public override void HitNPCEffects(NPC npc, NPC.HitInfo hit, int damageDone)
        {
       
            SoundEngine.PlaySound(DTAssetLib.SwordSounds.PiercingHit with { MaxInstances = 0, PitchVariance = 0.4f, Pitch = -0.3f }, npc.Center);
        }

        public override void OnStartSwing()
        {
            Vector2 toMouse = Main.MouseWorld - Projectile.Center;
            toMouse.Normalize();

            Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, (toMouse * (22 * Owner.GetTotalAttackSpeed(DamageClass.Melee))), ModContent.ProjectileType<GoliathBeam>(), Projectile.damage, 5, Projectile.owner);
        }

        bool f1 = false;
        public override void BetweenSwing(ref int LastSwing)
        {
            if (!f1)
            {

                f1 = true;
            }
        }

        public override void DrawUnderBlade()
        {

        }
        public override void DrawOverBlade()
        {
            Texture2D Aura = ModContent.Request<Texture2D>(DTAssetLib.ExtrasPath + "/GoliathAura").Value;
            Main.EntitySpriteDraw(Aura, Projectile.Center - Main.screenPosition, null, Main.DiscoColor.Pastel(0.5f), Projectile.rotation + DrawInfo.Offset, DrawInfo.Origin, Projectile.scale * TungstenEnchantAdjustment, DrawInfo.SpriteEffects);
        }

        public Vector2 swordTip;
        public Line SwordLine;
        public override void ExtraEffects()
        {
            swordTip = Projectile.Center + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * Projectile.scale);

            Player player = Main.player[Projectile.owner];

        }
    }
}