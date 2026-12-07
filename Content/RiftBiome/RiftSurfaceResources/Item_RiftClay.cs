using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.RiftBiome.RiftSurfaceResources
{
    public class Item_RiftClay : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            Item.material = true;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tile_RiftClay>());
            Item.width = 12;
            Item.height = 12;
        }

        public override void AddRecipes()
        {

        }

    }
}