using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Tiles.Furniture.Vesper
{
    //It seems columns follow special logic that allows them to have taller frames with taller gaps. Until I figure out how to replicate it on a tile that isnt frameimportant, this is unobtainable,
    public class Item_DreamstoneColumn : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 15;

        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tile_DreamstoneColumn>());
            Item.width = 12;
            Item.height = 12;
            Item.value = 3000;
        }

        public override void AddRecipes()
        {
            /*
            CreateRecipe(2)
                .AddIngredient<Item_Dreamstone>()
                .AddTile(TileID.WorkBenches)
                .Register();

            */
        }
    }
}
