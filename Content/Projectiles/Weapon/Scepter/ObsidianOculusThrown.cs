using Microsoft.Xna.Framework;
using Talid.Content.Projectiles.ParentClasses;
using Terraria.ID;

namespace Talid.Content.Projectiles.Weapon.Scepter
{
    public class ObsidianOculusThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = Color.White;
            WidthDim = 34;
            HeightDim = 34;
            DustType = DustID.Obsidian;
            base.SetDefaults();
        }
    }

}

