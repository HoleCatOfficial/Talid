using Terraria;
using Terraria.ModLoader;

namespace Talid.Content.Resources.Cloths
{
    public class GreenCloth : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.StaticDefaultToCloth();
        }

        public override void SetDefaults()
        {
            Item.DefaultToCloth();
        }

        public override void AddRecipes()
        {
            Item.DefaultRecipe(ModContent.ItemType<ChlorophyllSolution>());
        }
    }
}