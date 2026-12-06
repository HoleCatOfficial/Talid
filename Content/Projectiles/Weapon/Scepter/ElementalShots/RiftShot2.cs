using Microsoft.Xna.Framework;
using Talid.Common;
using Talid.Content.Buffs;
using Talid.Content.Dusts;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Scepter.ElementalShots
{
    public class RiftShot2 : ElementalScepterShot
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
            TrailColor = ColorLib.Rift;
            DustColor = Color.White;
            TravelDust = ModContent.DustType<RiftDust>();
            KillDust = ModContent.DustType<RiftDust>();
            Projectile.Resize(16, 16);
            TrailAmplitude = 10f;

            Debuff = ModContent.BuffType<DaylightOverload>();
            DebuffTime = 300;
            DetectionRad = 1200;
        }
    }
}