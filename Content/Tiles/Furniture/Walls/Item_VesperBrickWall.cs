using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talid.Content.Tiles.Furniture.Vesper;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Tiles.Furniture.Walls
{
    public class Item_VesperBrickWall : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 400;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableWall(ModContent.WallType<Wall_VesperBrickWall>());
        }
        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient<Item_VesperBrick>()
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
