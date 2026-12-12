using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Resources.Cloths
{
    public class BlueCloth : ModItem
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
            Item.DefaultRecipe(ItemID.MushroomGrassSeeds);
        }
    }
}