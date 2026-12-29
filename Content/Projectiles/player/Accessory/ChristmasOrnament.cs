using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.player.Accessory
{
    public class ChristmasOrnament : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            DTUtils.CantTriggerEquipEffects[Type] = true;
            Main.projFrames[Type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.OrnamentFriendly);
            Projectile.aiStyle = -1;
            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.frame = Main.rand.Next(4);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Main.EntitySpriteDraw(DTUtils.CenteredDraw(Projectile, lightColor));
            return false;
        }
        
        public override void AI()
        {
            Projectile.rotation += 0.05f * Projectile.velocity.X;
            Projectile.velocity *= 0.95f;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27);
        }
    }
}
