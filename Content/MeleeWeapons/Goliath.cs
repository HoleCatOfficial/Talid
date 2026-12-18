using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.MeleeWeapons
{
    /*
    public class GoliathBeam : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.TerraBeam);
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.aiStyle = 27; // Terra Beam AI style
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3;
            Projectile.timeLeft = 600;
            Projectile.light = 0.5f;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.extraUpdates = 1;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            // Apply custom color to the projectile
            Color BeamColor = new Color(Main.DiscoR / 2, (byte)(Main.DiscoG / 1.25f), (byte)(Main.DiscoB / 1.5f));
            lightColor = BeamColor;

            // Draw the projectile with the custom color
            Main.EntitySpriteDraw(TextureAssets.Projectile[Projectile.type].Value, Projectile.Center - Main.screenPosition, null, BeamColor, Projectile.rotation, new Vector2(Projectile.width / 2, Projectile.height / 2), Projectile.scale, SpriteEffects.None, 0);
            return false; // Return false to prevent the default drawing logic
        }
    }
    */
    public class Goliath : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 78; 
            Item.height = 78; 

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 20; 
            Item.useAnimation = 20;
            Item.autoReuse = true;

            Item.DamageType = DamageClass.Melee;
            Item.damage = 11;
            Item.knockBack = 6;
            Item.crit = 6;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            Item.value = Item.buyPrice(gold: 1);
            Item.SetSpecialMeleeStats();
            Item.rare = ModContent.RarityType<VesperRarity>();
            Item.shoot = ModContent.ProjectileType<GoliathSwing>();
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
                .AddIngredient<Vesper>(7)
                .AddIngredient(ItemID.SilverBar, 7)
                .AddIngredient(ItemID.Obsidian, 18)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}