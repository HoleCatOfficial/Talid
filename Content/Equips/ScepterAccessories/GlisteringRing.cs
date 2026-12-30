using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Talid.Content.Equips.ScepterAccessories
{
    public class GlisteringRing : PreHardmodeScroll
    {
        public override void SetStaticDefaults()
        {
            DTUtils.NoUpgradeStack[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 30;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.ScepterUseEffects().Add(new GalantineScrollStars());
        }

        public override void AddRecipes()
        {
            if (DTCrossMod.RemnantsIsLoaded)
            {
                CreateRecipe()
                    .AddIngredient<ConstitutionArtifact>(3)
                    .Register();
            }
        }
    }

    public class GalantineScrollStars : ScepterUseEffect
    {
        public override string Name => "GalantineStars";

        public override void PrimaryFire(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 Velocity, int Type, int Damage, float Knockback)
        {
            if (Main.rand.NextBool(5))
            {
                 Projectile.NewProjectile(source, position + Main.rand.NextVector2Circular(9, 9), Velocity.RotatedByRandom(0.7f) * 1.8f, ModContent.ProjectileType<ConstitutionStarFriendly>(), Damage / 3, 4, player.whoAmI);
            }
        }
    }
}