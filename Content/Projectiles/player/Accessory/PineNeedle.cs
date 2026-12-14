using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.player.Accessory
{
    public class PineNeedle : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            DTUtils.CantTriggerEquipEffects[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.PineNeedleFriendly);
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
        }

    }
}
