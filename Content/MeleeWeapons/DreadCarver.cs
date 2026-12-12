
using CalamityEntropy.Content.Items;
using Talid.Common;
using Talid.Content.Projectiles.Weapon.Melee;
using Talid.Content.Resources;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.MeleeWeapons
{

    [JITWhenModsEnabled(DTCrossMod.CallOfVoidName)]
    [ExtendsFromMod(DTCrossMod.CallOfVoidName)]
    public class DreadCarver : ModItem
    {
        public override void SetStaticDefaults()
        {

        }

        public override void SetDefaults()
        {
            Item.width = 142;
            Item.height = 136;
            Item.value = Item.sellPrice(gold: 2, silver: 50);
            Item.rare = ItemRarityID.Purple;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.channel = true;
            Item.autoReuse = true;
            Item.reuseDelay = 10;
            Item.knockBack = 7;
            Item.damage = 1200;
            Item.DamageType = ModContent.GetInstance<DTTrueMeleeClass>();
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.shoot = ModContent.ProjectileType<DreadCarverProjectile>();
            Item.UseSound = new SoundStyle(DTAssetLib.AudioPath + "/Afterslash") with { Pitch = 0.6f, PitchVariance = 0.4f, MaxInstances = 0 };

        }

        public override bool MeleePrefix()
        {
            return true;
        }

        [JITWhenModsEnabled(DTCrossMod.CallOfVoidName)]
        public override void AddRecipes()
        {
            if (DTCrossMod.CallOfVoidIsLoaded)
            {
                CreateRecipe()
                    .AddIngredient<WraithSoulEssence>(12)
                    .AddIngredient<PhantasmalRemnant>(8)
                    .AddIngredient(ItemID.LunarBar, 8)
                    .AddIngredient(ItemID.MonkStaffT2)
                    .AddTile(TileID.LunarCraftingStation)
                    .Register();
            }
        }
    }
}