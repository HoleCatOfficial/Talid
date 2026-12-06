using Microsoft.Xna.Framework;
using Talid.Common;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Scepter.ElementalShots
{
    public class ShadowFireShot : ElementalScepterShot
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

            TrailColor = Color.Purple;
            DustColor = Color.White;
            TravelDust = DustID.Shadowflame;
            KillDust = DustID.Shadowflame;
            Projectile.Resize(16, 16);
            TrailAmplitude = 10f;

            Debuff = BuffID.ShadowFlame;
            DebuffTime = 300;
            DetectionRad = 1200;
        }
    }
}