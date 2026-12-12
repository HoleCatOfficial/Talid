using Microsoft.Xna.Framework;
using Talid.Common;
using Talid.Content.Buffs;
using Talid.Content.Dusts;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Scepter
{
    public class RiftScepterThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = ColorLib.Rift;
            WidthDim = 34;
            HeightDim = 34;
            DustType = ModContent.DustType<RiftDust>();
            base.SetDefaults();
        }



        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<HeliouricShock>(), 600);
            base.OnHitNPC(target, hit, damageDone);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {

            base.OnTileCollide(oldVelocity);

            return false;
        }

    }
}

