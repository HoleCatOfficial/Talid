using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Equips.ScepterAccessories
{
    public class ShadeInfernoPendant : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 20;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ModContent.RarityType<WineRarity>();
            Item.accessory = true;
        }


        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage<ScepterClass>() += 0.055f;
            player.GetModPlayer<ShadeInfernoPendantPlayer>().Active = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ShimmeringShards>(7)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class ShadeInfernoPendantPlayer : ModPlayer
    {
        public bool Active = false;

        public override void ResetEffects()
        {
            Active = false;
        }
        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (proj.DamageType.CountsAsClass<ScepterClass>() && !DTUtils.CantTriggerEquipEffects[proj.type] && Main.rand.NextBool(3) && Active)
            {
                ShimmeringFlames.ShimmerBurn(target);
            }
        }
    }
}