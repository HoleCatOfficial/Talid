using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Equips
{
   
    [AutoloadEquip(EquipType.Legs)]
    public class HeliciteChausses : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ModContent.RarityType<HeliciteRarity>();
            Item.defense = 15;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetArmorPenetration(DamageClass.Generic) += 10;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Item_HeliciteCrystal>(15)
                .AddIngredient<Item_RiftClay>(10)
                .AddIngredient(ItemID.Silk, 15)
                .AddTile<Tile_RiftConfigurator>()
                .Register();
        }
    }
}