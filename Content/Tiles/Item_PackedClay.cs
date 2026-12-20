using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Tiles
{
    public class Item_PackedClay : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 40;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 15;

        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tile_PackedClay>());
            Item.width = 12;
            Item.height = 12;
            Item.value = 3;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ClayBlock, 2)
                .Register();
        }
    }
}