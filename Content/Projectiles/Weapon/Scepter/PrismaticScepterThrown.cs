using Talid.Content.Dusts;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Scepter
{
    public class PrismaticScepterThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = Main.DiscoColor;
            WidthDim = 40;
            HeightDim = 40;
            DustType = ModContent.DustType<ColorableNeonDust>();
            base.SetDefaults();
        }
    }
}

