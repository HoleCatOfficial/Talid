using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Buffs.Whip
{
    public class HeliciteWhipTagBuff : ModBuff
    {
        public static readonly int TagDamage = 28;

        public override void SetStaticDefaults()
        {
            BuffID.Sets.IsATagBuff[Type] = true;
        }
    }
}