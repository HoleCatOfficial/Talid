using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Helpers;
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

    public class TwilightInfernoSwing : BaseBroadswordProjectile
    {

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 120;
            Projectile.height = 120;
            UsesDefaultSweepFX = true;
            UsesFireSweepFX = true;
            SweepHighlightColor = Color.Magenta; 
            SweepColor = Color.Indigo;
            SwingSpeed = 0.2f;

            Glowmask = ModContent.Request<Texture2D>($"{Texture}_Glow");
        }

        public override SoundStyle Swing => DTAssetLib.SwordSounds.StandardSwing with { PitchVariance = 0.2f, Pitch = -0.3f };

        public override void HitNPCEffects(NPC npc, NPC.HitInfo hit, int damageDone)
        {
            npc.AddBuff(BuffID.ShadowFlame, 300);
            SoundEngine.PlaySound(DTAssetLib.IdriGreatswordSlice(ChildSafety.Disabled) with { MaxInstances = 0, PitchVariance = 0.4f }, npc.Center);
            if (hit.Crit)
            {
                Projectile.NewProjectile(Projectile.GetSource_OnHit(npc), npc.Center, Vector2.Zero, ModContent.ProjectileType<ShadowExplosion>(), Projectile.damage, 10, Owner.whoAmI);
            }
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

            for (int i = 0; i < 2; i++)
            {
                Dust.NewDustPerfect(ppt[Main.rand.Next(15)], ModContent.DustType<ColorableNeonDust>(), SwordLine.GetLineRotation.ToRotationVector2() * 2, 0, Color.DarkMagenta * 0.5f, 3f);
                //PRTLoader.NewParticle(DTUtils.Fire[Main.rand.Next(DTUtils.Fire.Length)], pt[Main.rand.Next(30)], SwordLine.GetLineRotation.ToRotationVector2() * 2, ColorLib.Wretched3, 0.5f, 20, ai2: 2);
            }

            ScaleMult = 1.15f;

            //SparkEdge(Main.player[Projectile.owner], 1f, ColorLib.Wretched3);
        }
    }
}