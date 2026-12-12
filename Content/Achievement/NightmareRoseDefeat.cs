using Terraria.ModLoader;

namespace Talid.Content.Achievement
{
    public class NightmareRoseDefeat : ModAchievement
    {
        public override void SetStaticDefaults()
        {
            // Achievement.SetCategory(AchievementCategory.Collector);
            AddNPCKilledCondition(ModContent.NPCType<NightmareRoseBoss>());
        }

        public override Position GetDefaultPosition() => new After("CHAMPION_OF_TERRARIA");
    }
}