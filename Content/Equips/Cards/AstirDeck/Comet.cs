using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Equips.Cards.AstirDeck
{
    public class Comet : CardItem
    {
        public override string CardName => "Comet";

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            ItemID.Sets.IsLavaImmuneRegardlessOfRarity[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 24;
            Item.maxStack = 1;
            Item.value = 1;
            Item.accessory = true;
            Item.rare = ItemRarityID.Cyan;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.luck += 0.14f;
        }
    }

    public class CometGlobalItem : GlobalItem
    {
        public override bool InstancePerEntity => true;
        public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
        {
            if ((item.type == ItemID.FloatingIslandFishingCrate || item.type == ItemID.FloatingIslandFishingCrateHard))
            {
                itemLoot.Add(ItemDropRule.ByCondition(new TimeDropRuleCondition(false), ModContent.ItemType<Comet>(), 15, 1, 1));
            }
        }
    }
}
