using Terraria;
using Terraria.ModLoader;


namespace Talid.Content.Equips
{
    [AutoloadEquip(EquipType.Body)]
    public class InsurgentBodyArmor : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 22;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ModContent.RarityType<PearlRarity>();
            Item.defense = 8;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Generic) += 7;
        }
    }
}