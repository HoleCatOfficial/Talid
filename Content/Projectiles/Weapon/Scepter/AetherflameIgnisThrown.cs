using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Talid.Content.Projectiles.ParentClasses;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Scepter
{
    public class AetherflameIgnisThrown : ThrownScepter
    {
        public override Asset<Texture2D> GlowMask => ModContent.Request<Texture2D>(Texture + "_Glow");

        public override void SetDefaults()
        {
            ThemeColor = Color.Coral;
            WidthDim = 48;
            HeightDim = 48;
            DustType = DustID.Torch;


            base.SetDefaults();
        }

        public override void PostAI()
        {
            base.PostAI();


        }
    }
}

