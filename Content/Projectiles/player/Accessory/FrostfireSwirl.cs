using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.player.Accessory
{
    public class FrostfireSwirl : ModProjectile
    {
        public override string Texture => DTUtils.NoTexture;
        public override void SetStaticDefaults()
        {
            DTUtils.CantTriggerEquipEffects[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.penetrate = -1;
            Projectile.timeLeft = 240;
            Projectile.tileCollide = false;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 20;
        }

        float rot = 0f;
        public override bool PreDraw(ref Color lightColor)
        {
            rot -= 0.1f;
            Main.EntitySpriteDraw(DTUtils.CenteredTexture(Projectile, DTAssetLib.Swirl2.Value, Color.DeepSkyBlue with { A = 0 } * 0.5f, rot, 0.2f));
            Main.EntitySpriteDraw(DTUtils.CenteredTexture(Projectile, DTAssetLib.Swirl2.Value, Color.DeepSkyBlue with { A = 0 }, rot * 1.6f, 0.15f));
            Main.EntitySpriteDraw(DTUtils.CenteredTexture(Projectile, DTAssetLib.Swirl2.Value, Color.White with { A = 0 }, rot * 2f, 0.13f));
            Main.EntitySpriteDraw(DTUtils.CenteredTexture(Projectile, DTAssetLib.FeatheredCircle.Value, Color.White with { A = 0 }, -rot, 0.6f));
            return false;
        }


        void DustSpawn()
        {
            Vector2 DustPoint = Projectile.Center + new Vector2(0f, 25f).RotatedBy(rot * 5);
            Vector2 outward = DustPoint.DirectionFrom(Projectile.Center).RotatedBy(0.1f);

            Dust d = Dust.NewDustPerfect(DustPoint, DustID.IceTorch, outward * Main.rand.NextFloat(1f, 3f));
            d.noGravity = true;
            d.scale = 1.8f;
        }

        public override void AI()
        {
            Projectile.velocity *= 0.95f;

            DustSpawn();

            if (Projectile.timeLeft <= 30)
            {
                Projectile.Opacity *= 0.8f;
                Projectile.scale *= 1.01f;
            }
        }


        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Frostburn, 300);
        }
    }
}
