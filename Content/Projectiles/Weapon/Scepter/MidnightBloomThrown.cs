using Microsoft.Xna.Framework;
using Talid.Content.Projectiles.ParentClasses;
using Terraria.ID;

namespace Talid.Content.Projectiles.Weapon.Scepter
{
    public class MidnightBloomThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = Color.Blue;
            WidthDim = 56;
            HeightDim = 54;
            DustType = DustID.BlueTorch;
            base.SetDefaults();
        }
    }
}

