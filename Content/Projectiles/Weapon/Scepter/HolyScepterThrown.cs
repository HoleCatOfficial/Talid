using Microsoft.Xna.Framework;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Talid.Content.Projectiles.Weapon.Scepter
{
    public class HolyScepterThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = Color.Red;
            WidthDim = 46;
            HeightDim = 46;
            DustType = DustID.RedTorch;
            base.SetDefaults();
        }
    }
}

