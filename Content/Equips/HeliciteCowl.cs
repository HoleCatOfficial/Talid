using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Equips
{
    // The AutoloadEquip attribute automatically attaches an equip texture to this item.
    // Providing the EquipType.Head value here will result in TML expecting a X_Head.png file to be placed next to the item's main texture.
    [AutoloadEquip(EquipType.Head)]
    public class HeliciteCowl : ModItem
    {


        public override void SetStaticDefaults()
        {


        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ModContent.RarityType<HeliciteRarity>();
            Item.defense = 20;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<HeliciteRobe>() && legs.type == ModContent.ItemType<HeliciteChausses>();
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Ranged) += 20;
        }


        public override void UpdateArmorSet(Player player)
        {
            player.GetDamage(DamageClass.Ranged) *= 1.25f;
            player.DefaultSetBonusText(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Item_HeliciteCrystal>(10)
                .AddIngredient<Item_RiftClay>(16)
                .AddIngredient(ItemID.Silk, 15)
                .AddTile<Tile_RiftConfigurator>()
                .Register();
        }
    }
}