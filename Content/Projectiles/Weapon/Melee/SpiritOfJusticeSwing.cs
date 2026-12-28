using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib.Content.Helpers;
using Talid.Common;
using Talid.Content.Dusts;
using Talid.Content.MeleeWeapons;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Melee
{
    public class SpiritOfJusticeSwing : BaseBroadswordProjectile
    {
        public override void SetStaticDefaults()
        {

        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 92;
            Projectile.height = 92;
            SweepColor = Color.Goldenrod;
            UsesDefaultSweepFX = true;
            SweepScale = 2f;
            Glowmask = ModContent.Request<Texture2D>($"{Texture}_Glow");
        }

        public override SoundStyle Swing => DTAssetLib.SwordSounds.SpiritOfJusticeSwing with { MaxInstances = 0, PitchVariance = 0.3f };

        public Vector2 swordTip;
        public Line SwordLine;
        public override void ExtraEffects()
        {
            swordTip = Projectile.Center + Projectile.rotation.ToRotationVector2() * (Projectile.Size.Length() * Projectile.scale);

            Player player = Main.player[Projectile.owner];

            SwordLine = new Line(player.Center, swordTip);
            Vector2[] pt = SwordLine.GetPointsAlongLine(30);

            for (int i = 0; i < 3; i++)
            {
                Dust.NewDustPerfect(pt[Main.rand.Next(30)], ModContent.DustType<ColorableNeonDust>(), SwordLine.GetLineRotation.ToRotationVector2() * 2, 0, Color.Red, 1);
            }


            if (player.HeldItem.ModItem is SpiritOfJustice Justice)
            {

                foreach (Projectile proj in Main.projectile)
                {
                    if ((proj.hostile) && proj.active)
                    {
                        Vector2 start = player.MountedCenter;
                        Vector2 end = start + Projectile.rotation.ToRotationVector2() * ((Projectile.Size.Length()) * Projectile.scale);
                        float collisionPoint = 0f;
                        Rectangle H = proj.Hitbox;

                        if (Collision.CheckAABBvLineCollision(H.TopLeft(), H.Size(), start, end, 15f * Projectile.scale, ref collisionPoint))
                        {
                            if (Justice.CanParry)
                            {
                                Parry(proj.Center);
                                Justice.ParryCooldown = SpiritOfJustice.MaxParryCooldown;

                                proj.velocity = -proj.velocity;
                                proj.friendly = true;

                                //Added after the initial demo video
                                Projectile.NewProjectile(Projectile.GetSource_Misc("SpiritOfJusticeParry"), proj.position, proj.velocity.RotatedByRandom(0.2f), ModContent.ProjectileType<SoulOfLight_Projectile>(), Projectile.damage / 2, 7, player.whoAmI);
                            }
                        }
                    }
                }
            }

            SparkEdge(Main.player[Projectile.owner], 1f, [Color.Goldenrod]);
        }

        public void Parry(Vector2 Position)
        {
            SoundEngine.PlaySound(DTAssetLib.Impacts.SpiritOfJusticeParry with { MaxInstances = 0, PitchVariance = 0.1f }, Projectile.Center);
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings() { IndexOfPlayerWhoInvokedThis = (byte)Projectile.owner, PositionInWorld = Position });
        }

        public override void HitNPCEffects(NPC npc, NPC.HitInfo hit, int damageDone)
        {
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.PaladinsHammer, new ParticleOrchestraSettings() { IndexOfPlayerWhoInvokedThis = (byte)Projectile.owner, PositionInWorld = Main.rand.NextVector2FromRectangle(npc.Hitbox) });
            ParticleOrchestrator.RequestParticleSpawn(false, ParticleOrchestraType.Excalibur, new ParticleOrchestraSettings() { IndexOfPlayerWhoInvokedThis = (byte)Projectile.owner, PositionInWorld = Main.rand.NextVector2FromRectangle(npc.Hitbox) });
            SoundEngine.PlaySound(DTAssetLib.Impacts.FleshHit with { MaxInstances = 0, PitchVariance = 0.1f }, Projectile.Center);
        }
    }
}