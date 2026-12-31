using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Common
{
    public class TreasureBagModification : GlobalItem
    {
        public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
        {
            if (item.type == ItemID.FrozenCrate)
            {
                itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrigidScroll>(), 3, 1, 1));
            }
            if (item.type == ItemID.LockBox)
            {
                itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<EnchantedScepter>(), 5, 1, 1));
            }

            if (item.type == ItemID.MoonLordBossBag)
            {
                itemLoot.Add(ItemDropRule.ByCondition(new Conditions.IsExpert(), ModContent.ItemType<LunacyParasite>(), 1, 1, 1));
            }
        }
    }

    public class NPCLootTableModification : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (npc.type == NPCID.Deerclops)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<NightmareCatcher>(), 15));
            }
            if (npc.type == NPCID.CursedSkull)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CurseScroll>(), 50));
            }

            if (npc.type == NPCID.MoonLordCore)
            {
                npcLoot.Add(ItemDropRule.ByCondition(new NotExpertDropRuleCondition(), ModContent.ItemType<LunacyParasite>(), 1));
            }
        }
    }
}
