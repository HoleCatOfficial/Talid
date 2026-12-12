using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.RiftBiome.RiftTundraResources
{
    public class Item_RiftSnow : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            Item.material = true;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tile_RiftSnow>());
            Item.width = 12;
            Item.height = 12;
        }

        public override void AddRecipes()
        {

        }

    }
}