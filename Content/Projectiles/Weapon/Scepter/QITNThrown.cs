using Talid.Common;
using Talid.Content.Projectiles.ParentClasses;
using Terraria.ID;

namespace Talid.Content.Projectiles.Weapon.Scepter
{
    public class QITNThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = ColorLib.LifeEcho;
            WidthDim = 56;
            HeightDim = 56;
            DustType = DustID.Glass;
            base.SetDefaults();
        }
    }
}

