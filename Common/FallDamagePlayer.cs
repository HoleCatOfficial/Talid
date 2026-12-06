using Terraria.ModLoader;

namespace Talid.Common
{
    public class FallDamagePlayer : ModPlayer
    {
        public override void PostUpdateMiscEffects()
        {
            if (DTVanillaChangesConfig.instance.NaturalFallDamageImmunity)
            {
                Player.noFallDmg = true;
            }
        }
    }
}
