using Terraria;
using Terraria.ModLoader;

namespace Talid.Content.Tiles.Riftplate
{
    public class Item_RiftArmChair : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tile_RiftArmChair>());
            Item.width = 16;
            Item.height = 34;
            Item.value = 150;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Item_Riftplate>(10)
                .AddIngredient<Living_Shadow>(8)
                .AddTile<Tile_RiftConfigurator>()
                .Register();
        }
    }
}