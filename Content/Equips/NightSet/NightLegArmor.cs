using Talid.Rarity.Scepter;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Equips.NightSet
{
    [AutoloadEquip(EquipType.Legs)]
    public class NightLegArmor : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ModContent.RarityType<WineRarity>();
            Item.defense = 10;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage<ScepterClass>() += 0.11f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.DarkShard, 5)
                .AddIngredient(ItemID.SoulofNight, 14)
                .AddIngredient(ItemID.CobaltBar, 4)
                .AddTile(TileID.DemonAltar)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemID.DarkShard, 5)
                .AddIngredient(ItemID.SoulofNight, 14)
                .AddIngredient(ItemID.PalladiumBar, 4)
                .AddTile(TileID.DemonAltar)
                .Register();
        }
    }
}