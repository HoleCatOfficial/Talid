using Microsoft.Xna.Framework;
using Talid.Common;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Scepter.ElementalShots
{
    public class CursedShot : ElementalScepterShot
    {
        public override string Texture => DTUtils.NoTexture;
        public override void SetStaticDefaults()
        {
            TrailType = 10;
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.friendly = true;
            Projectile.hostile = false;
            TrailColor = ColorLib.CursedFlames;
            DustColor = Color.White;
            TravelDust = DustID.CursedTorch;
            KillDust = DustID.CursedTorch;
            Projectile.Resize(16, 16);
            TrailAmplitude = 10f;

            Debuff = BuffID.CursedInferno;
            DebuffTime = 300;
            DetectionRad = 1200;
        }
    }
}