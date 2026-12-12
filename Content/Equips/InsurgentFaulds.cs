using Terraria;
using Terraria.ModLoader;

namespace Talid.Content.Equips
{
    [AutoloadEquip(EquipType.Legs)]
    public class InsurgentFaulds : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ModContent.RarityType<PearlRarity>();
            Item.defense = 6;
        }

        public override void UpdateEquip(Player player)
        {
            player.ScepterClass().ThrowSpeedModifier += 0.1f;
        }
    }
}