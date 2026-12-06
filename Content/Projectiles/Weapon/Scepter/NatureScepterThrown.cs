using Microsoft.Xna.Framework;
using Talid.Content.Projectiles.ParentClasses;
using Talid.Content.Projectiles.player.Accessory;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Scepter
{
    public class NatureScepterThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = Color.Green;
            WidthDim = 34;
            HeightDim = 34;
            DustType = DustID.JungleSpore;
            base.SetDefaults();
        }

        public override void AI()
        {
            if (Main.rand.NextBool(3)) // 33% chance per tick
            {
                Projectile newProjectile = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity * 0.2f, ModContent.ProjectileType<PoisonCloud>(), (int)(Projectile.damage * 0.7f), 2, Projectile.owner);
            }
            base.AI();
        }
    }
}

