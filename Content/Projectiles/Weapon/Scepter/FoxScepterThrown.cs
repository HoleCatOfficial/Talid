using Microsoft.Xna.Framework;
using Talid.Content.Projectiles.ParentClasses;
using Terraria.ID;

namespace Talid.Content.Projectiles.Weapon.Scepter
{
    public class FoxScepterThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = Color.Orange;
            WidthDim = 34;
            HeightDim = 34;
            DustType = DustID.Iron;
            base.SetDefaults();
        }
    }
}

