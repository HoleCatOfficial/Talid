using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Tiles.Furniture.Vesper
{
    public class Item_VesperChandelier : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 15;

        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tile_VesperChandelier>());
            Item.width = 12;
            Item.height = 12;
            Item.value = 3000;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Item_VesperBrick>(4)
                .AddIngredient(ItemID.Torch, 2)
                .AddIngredient(ItemID.Chain)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
    

}
