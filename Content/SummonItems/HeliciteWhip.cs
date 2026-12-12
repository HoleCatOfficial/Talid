using Terraria;
using Terraria.ModLoader;

namespace Talid.Content.SummonItems
{
    public class HeliciteWhip : ModItem
    {

        public override void SetDefaults()
        {
            Item.width = 38;
            Item.height = 34;
            Item.DefaultToWhip(ModContent.ProjectileType<HeliciteWhipProjectile>(), 120, 2, 14);
            Item.rare = ModContent.RarityType<HeliciteRarity>();
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Item_HeliciteCrystal>(8)
                .AddIngredient<RiftWhip>()
                .AddTile<Tile_RiftConfigurator>()
                .Register();
        }

        public override bool MeleePrefix()
        {
            return true;
        }
    }
}