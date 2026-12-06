using Microsoft.Xna.Framework;
using Talid.Content.Projectiles.ParentClasses;
using Terraria.ID;

namespace Talid.Content.Projectiles.Weapon.Scepter
{
    public class EmberCaneThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = Color.OrangeRed;
            WidthDim = 46;
            HeightDim = 38;
            DustType = DustID.Torch;
            base.SetDefaults();
        }
    }
}

