using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.RangedItems
{
    public class StellarBow : ModItem
    {
        public override void SetStaticDefaults()
        {
            if (ModLoader.HasMod("QoLCompendium"))
            {
                ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<StellarFlames>();
            }
        }
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 72;
            Item.value = Item.sellPrice(gold: 25, silver: 70);
            Item.rare = ModContent.RarityType<StellarRarity>();
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 10;
            Item.autoReuse = true;
            Item.damage = 50;
            Item.DamageType = DamageClass.Ranged;
            Item.channel = true;
            Item.crit = 16;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.shoot = ModContent.ProjectileType<StellarBowHoldout>();
            Item.shootSpeed = 0;
        }

        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }

        public override bool RangedPrefix()
        {
            return true;
        }

        public override void AddRecipes()
        {
            if (DTCrossMod.WGIIsLoaded)
            {
                CreateRecipe()
                    .AddIngredient<ConstitutionArtifact>(3)
                    .Register();
            }
        }
    }
}