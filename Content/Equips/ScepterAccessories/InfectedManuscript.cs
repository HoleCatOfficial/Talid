using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Equips.ScepterAccessories
{
    public class InfectedManuscript : LateHardmodeScroll
    {
        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 32;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(ModContent.GetInstance<ScepterClass>()) *= 1.1f;
            player.ThrownScepterEffects().Add(new UnholyEyeEffect());
            player.ThrownScepterEffects().Add(new IchorScrollBlisterEffect());
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<IchorScroll>(), 1)
                .AddIngredient(ModContent.ItemType<CursedFlameScroll>(), 1)
                .AddIngredient(ModContent.ItemType<WretchedShards>(), 3)
                .AddIngredient(ModContent.ItemType<PrimalShards>(), 3)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}