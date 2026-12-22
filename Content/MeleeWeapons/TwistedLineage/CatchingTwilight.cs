using GlowmaskHelper.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.MeleeWeapons.TwistedLineage
{
    [AutoloadGlowmask]
    public class CatchingTwilight : ModItem
    {

        public override void SetStaticDefaults()
        {
            DTUtils.isSpecialSwingSword[Type] = true;
            DTUtils.TooltipScaleMult[Type] = 1.15f;
            Main.RegisterItemAnimation(Type, new DrawAnimationVertical(4, 5));
        }

        public override void SetDefaults()
        {
            Item.width = 120;
            Item.height = 120;
            Item.value = Item.sellPrice(gold: 2, silver: 50);
            Item.rare = ItemRarityID.White;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;

            Item.knockBack = 5;
            Item.autoReuse = true;
            Item.damage = 97;
            Item.DamageType = DamageClass.Melee;
            Item.crit = 22;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.shoot = ModContent.ProjectileType<CatchingTwilightSwing>();
            Item.channel = true;
        }

        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }

        public override bool MeleePrefix()
        {
            return true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Umbra>()
                .AddIngredient(ItemID.ShadowFlameKnife)
                .AddIngredient<CarbonizedFlesh>(4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}