using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Equips
{
    [AutoloadEquip(EquipType.Legs)]
    public class TenebrousDemonChausses : ModItem
    {

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 8);
            Item.rare = ModContent.RarityType<ShimmeringRarity>();
            Item.defense = 27;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetAttackSpeed(DamageClass.Ranged) += 0.16f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<RiftGuardChausses>(1)
                .AddIngredient<Tenebris>(6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}