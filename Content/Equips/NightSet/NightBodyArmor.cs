using Talid.Rarity.Scepter;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Equips.NightSet
{

    [AutoloadEquip(EquipType.Body)]
    public class NightBodyArmor : ModItem
    {
        public int equipBack = -1;

        public override void Load()
        {
            if (Main.netMode != NetmodeID.Server)
            {
                equipBack = EquipLoader.AddEquipTexture(Mod, $"{Texture}_{EquipType.Back}", EquipType.Back, this);
            }
        }

        public override void SetStaticDefaults()
        {
            ArmorIDs.Body.Sets.IncludedCapeBack[Item.bodySlot] = equipBack;
            ArmorIDs.Body.Sets.IncludedCapeBackFemale[Item.bodySlot] = equipBack;
        }
        public override void SetDefaults()
        {
            Item.width = 50;
            Item.height = 24;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ModContent.RarityType<WineRarity>();
            Item.defense = 10;
        }

        public override void UpdateEquip(Player player)
        {
            player.ScepterClass().Range += 60;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.DarkShard, 6)
                .AddIngredient(ItemID.SoulofNight, 16)
                .AddIngredient(ItemID.CobaltBar, 9)
                .AddTile(TileID.DemonAltar)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemID.DarkShard, 6)
                .AddIngredient(ItemID.SoulofNight, 16)
                .AddIngredient(ItemID.PalladiumBar, 9)
                .AddTile(TileID.DemonAltar)
                .Register();
        }
    }
}