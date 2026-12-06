using Talid.Content.Resources;
using Talid.Content.RiftArsenal;
using Talid.Content.Tiles.RiftConfigurator;
using Talid.Content.Tiles.Riftplate;
using Talid.Rarity;
using Terraria;
using Terraria.ModLoader;

namespace Talid.Content.Equips
{
    [AutoloadEquip(EquipType.Legs)]
    public class RiftplateTitanGreaves : ModItem, IRechargeFunctionality
    {
        public bool Energized
        {
            get
            {
                return Main.LocalPlayer.GetModPlayer<Recharge>().Energized;
            }
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ModContent.RarityType<RiftRarity>();
            Item.defense = 10;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetArmorPenetration(DamageClass.Generic) += 2;

            if (Energized)
            {
                player.GetDamage(DamageClass.Generic) += 0.1f;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Living_Shadow>(30)
                .AddIngredient<Item_Riftplate>(10)
                .AddTile<Tile_RiftConfigurator>()
                .Register();
        }
    }
}