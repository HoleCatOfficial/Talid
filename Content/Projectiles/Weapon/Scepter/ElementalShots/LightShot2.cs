using Microsoft.Xna.Framework;
using Talid.Common;
using Talid.Content.Buffs;
using Talid.Content.Dusts;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Scepter.ElementalShots
{
    public class LightShot2 : ElementalScepterShot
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

            TrailColor = new Color(220, 29, 183);
            DustColor = new Color(220, 29, 183);
            TravelDust = ModContent.DustType<ColorableNeonDust>();
            KillDust = ModContent.DustType<ColorableNeonDust>();
            Projectile.Resize(16, 16);
            TrailAmplitude = 10f;

            Debuff = ModContent.BuffType<LightInferno>();
            DebuffTime = 300;
            DetectionRad = 1200;
        }
    }
}