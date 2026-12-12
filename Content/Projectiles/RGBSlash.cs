using Talid.Content.Buffs;
using Talid.Content.Projectiles.ParentClasses;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles
{
    public class RGBSlash : LinearSlash
    {
        public override string Texture => "Talid/Content/Extras/144Slash";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Blending = true;
            themeColor = Main.DiscoColor;
            DustType = DustID.FireworksRGB;
            DustUsesColor = true;
            DustScale = 3f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<SoulInferno>(), 600);
        }
    }
}