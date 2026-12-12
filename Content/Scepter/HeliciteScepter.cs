using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Scepter
{
    public class HeliciteScepter : ScepterItem
    {
        public override int Width => 68;
        public override int Height => 68;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            // First let the base class handle core setup
            base.SetDefaults();

            // Override stats unique to this scepter
            ShootDMG = 130;
            ShootCrit = 4;
            ThrowCrit = 64;
            KB = 1;
            AdditiveValue = Item.sellPrice(silver: 80);
            Rarity = ModContent.RarityType<PaleFuchsiaRarity>();

            // Assign projectile types
            ShootID = ModContent.ProjectileType<SquareCrystal>();
            ThrowID = ModContent.ProjectileType<HeliciteScepterThrown>();

            // Optional: change sounds
            ShootSound = SoundID.Item25;
            ThrowSound = SoundID.Item169;

            // Refresh defaults after overriding values
            base.SetDefaults();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<HolyScepter>()
            .AddIngredient<Item_HeliciteCrystal>(35)
            .AddTile<Tile_RiftConfigurator>()
            .Register();
        }
    }
}