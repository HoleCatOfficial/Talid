using Microsoft.Xna.Framework;
using Talid.Common;
using Talid.Content.Projectiles.ParentClasses;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Fargos
{
    [JITWhenModsEnabled(DTCrossMod.FargosSoulsName)]
    public class TwistedScepterThrown : ThrownScepter
    {
        public override void SetDefaults()
        {
            ThemeColor = Color.Lavender;
            WidthDim = 34;
            HeightDim = 34;
            DustType = DustID.Gold;
            base.SetDefaults();
        }

        public override void AI()
        {
            base.AI();

        }
    }
}

