using Terraria;
using Terraria.ModLoader;

namespace Talid.Content.Tiles.Riftplate
{
    public class Item_RiftDoor : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tile_RiftDoorClosed>());
            Item.width = 14;
            Item.height = 28;
            Item.value = 150;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddIngredient<Item_Riftplate>(10)
                .AddTile<Tile_RiftConfigurator>()
                .Register();
        }
    }
}