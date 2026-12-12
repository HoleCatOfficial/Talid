using Terraria.ModLoader;

namespace Talid.Content.Achievement
{
    public class ConstitutionDefeat : ModAchievement
    {
        public override void SetStaticDefaults()
        {
            AddNPCKilledCondition(ModContent.NPCType<ConstitutionBoss>());
        }

        public override Position GetDefaultPosition() => new After("BONED");
    }
}