using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Equips
{
    [AutoloadEquip(EquipType.Body)]
    public class TenebrousDemonChestplate : ModItem
    {

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ModContent.RarityType<ShimmeringRarity>();
            Item.defense = 21;
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.1f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<RiftGuardChestPlate>(1)
                .AddIngredient<Tenebris>(6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}