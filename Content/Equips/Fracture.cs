using Terraria;
using Terraria.ModLoader;

namespace Talid.Content.Equips
{
    // The AutoloadEquip attribute automatically attaches an equip texture to this item.
    // Providing the EquipType.Head value here will result in TML expecting a X_Head.png file to be placed next to the item's main texture.
    [AutoloadEquip(EquipType.Head)]
    public class Fracture : ModItem
    {

        public override void SetDefaults()
        {
      
        }

        // IsArmorSet determines what armor pieces are needed for the setbonus to take effect
        //public override bool IsArmorSet(Item head, Item body, Item legs) {
        //return body.type == ModContent.ItemType<ExampleBreastplate>() && legs.type == ModContent.ItemType<ExampleLeggings>();
        //}

        // UpdateArmorSet allows you to give set bonuses to the armor.
        //public override void UpdateArmorSet(Player player) {
        //player.setBonus = SetBonusText.Value; // This is the setbonus tooltip: "Increases dealt damage by 20%"
        //player.GetDamage(DamageClass.Generic) += AdditiveGenericDamageBonus / 100f; // Increase dealt damage for all weapon classes by 20%
        //}

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        //public override void AddRecipes() {
        //CreateRecipe()
        //.Register();
        //}
    }
}
