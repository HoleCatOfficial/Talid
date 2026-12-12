using Microsoft.Xna.Framework;
using Talid.Content.Projectiles.ParentClasses;
using Terraria.ID;

namespace Talid.Content.Projectiles.Weapon.Scepter
{
    public class LivingWoodCaneThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = Color.LawnGreen;
            WidthDim = 34;
            HeightDim = 34;
            DustType = DustID.GrassBlades;
            base.SetDefaults();
        }
    }
}

