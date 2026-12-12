using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Talid.Content.Scepter
{
    public class ElementalScepterProfile
    {
        public Mod Mod;
        public int ProjectileType;
        public int ItemType;
        public Color Color;
        public LocalizedText Descriptor;

        public ElementalScepterProfile(Mod mod, int projectileType, int itemType, Color color, LocalizedText descriptor)
        {
            Mod = mod;
            ProjectileType = projectileType;
            ItemType = itemType;
            Color = color;
            Descriptor = descriptor;
        }

        public TooltipLine ToTooltipLine(string Name)
        {
            return new TooltipLine(Mod, Name, Descriptor.ToString()) { OverrideColor = Color };
        }
    }

    public class ElementalScepter : ScepterItem
    {
        public override int Width => 48;
        public override int Height => 48;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            
        }

        public override void SetDefaults()
        {
            // First let the base class handle core setup
            base.SetDefaults();

            // Override stats unique to this scepter
            ShootDMG = 70;
            ShootCrit = 30;
            ThrowCrit = 14;
            KB = 4;
            AdditiveValue = Item.sellPrice(silver: 80);
            Rarity = ModContent.RarityType<CerisePinkRarity>();

            // Assign projectile types
            ShootID = ModContent.ProjectileType<LightShot>();
            ThrowID = ModContent.ProjectileType<ElementalScepterThrown>();

            // Optional: change sounds
            ShootSound = SoundID.Item60;
            ThrowSound = SoundID.Item169;

            // Refresh defaults after overriding values
            base.SetDefaults();
        }

        public override void ShootDefaults()
        {
            base.ShootDefaults();
            Item.shootSpeed = 2f;
            Item.useTime = 20;
            Item.useAnimation = 60;
        }

        public static List<ElementalScepterProfile> Profiles = new()
        {
            new ElementalScepterProfile(ModContent.GetInstance<TalidMod>(), ModContent.ProjectileType<FireShot>(), ModContent.ItemType<EmberCane>(), ColorLib.HellFire, Language.GetText("Mods.Talid.Items.EmberCane.Profile")),
            new ElementalScepterProfile(ModContent.GetInstance<TalidMod>(), ModContent.ProjectileType<IceShot>(), ModContent.ItemType<FrostScepter>(), Color.SkyBlue, Language.GetText("Mods.Talid.Items.FrostScepter.Profile")),
            new ElementalScepterProfile(ModContent.GetInstance<TalidMod>(), ModContent.ProjectileType<ElectricShot>(), ModContent.ItemType<ThunderScepter>(), Color.DeepSkyBlue, Language.GetText("Mods.Talid.Items.ThunderScepter.Profile")),
            new ElementalScepterProfile(ModContent.GetInstance<TalidMod>(), ModContent.ProjectileType<VenomShot>(), ModContent.ItemType<NatureScepter>(), Color.OliveDrab, Language.GetText("Mods.Talid.Items.NatureScepter.Profile")),
            new ElementalScepterProfile(ModContent.GetInstance<TalidMod>(), ModContent.ProjectileType<ShadowFireShot>(), ModContent.ItemType<ShadowScepter>(), Color.DarkMagenta, Language.GetText("Mods.Talid.Items.ShadowScepter.Profile")),
            new ElementalScepterProfile(ModContent.GetInstance<TalidMod>(), ModContent.ProjectileType<GalantineShot>(), ModContent.ItemType<StellarFoxScepter>(), ColorLib.StellarFireGradientLooping(), Language.GetText("Mods.Talid.Items.StellarFoxScepter.Profile")),
            new ElementalScepterProfile(ModContent.GetInstance<TalidMod>(), ModContent.ProjectileType<LightShot2>(), ModContent.ItemType<BalanceScepter>(), ColorLib.SoulOfLightColor, Language.GetText("Mods.Talid.Items.BalanceScepter.ProfileLight")),
            new ElementalScepterProfile(ModContent.GetInstance<TalidMod>(), ModContent.ProjectileType<NightShot>(), ModContent.ItemType<BalanceScepter>(), ColorLib.SoulOfNightColor, Language.GetText("Mods.Talid.Items.BalanceScepter.ProfileNight")),
            new ElementalScepterProfile(ModContent.GetInstance<TalidMod>(), ModContent.ProjectileType<CursedShot>(), ModContent.ItemType<InfectedScepter>(), ColorLib.InfectedGradient, Language.GetText("Mods.Talid.Items.InfectedScepter.ProfileCursed")),
            new ElementalScepterProfile(ModContent.GetInstance<TalidMod>(), ModContent.ProjectileType<IchorShot>(), ModContent.ItemType<InfectedScepter>(), ColorLib.InfectedGradient, Language.GetText("Mods.Talid.Items.InfectedScepter.ProfileIchor")),
            new ElementalScepterProfile(ModContent.GetInstance<TalidMod>(), ModContent.ProjectileType<RiftShot2>(), ModContent.ItemType<HeliciteScepter>(), ColorLib.HeliciteBlue, Language.GetText("Mods.Talid.Items.HeliciteScepter.Profile")),
        };


        

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (player.altFunctionUse != 2)
            {
                type = Profiles[Main.rand.Next(Profiles.Count)].ProjectileType;
                SoundEngine.PlaySound(Item.UseSound, position);
            }
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            for (int i = 0; i < Profiles.Count; i++)
            {
                tooltips.Add(Profiles[i].ToTooltipLine(""));
            }
            tooltips.Add(new TooltipLine(Mod, "ElementalScepterSpecialText", "MASTER OF THE ELEMENTS"));
        }

        public override bool PreDrawTooltip(
        ReadOnlyCollection<TooltipLine> lines,
        ref int x,
        ref int y)
        {
            float drawY = y;

            for (int i = 0; i < lines.Count; i++)
            {
                TooltipLine line = lines[i];
                Vector2 size = FontAssets.MouseText.Value.MeasureString(line.Text);

                if (line.Mod == Mod.Name && line.Name == "ElementalScepterSpecialText")
                {
                    //Documentation saved my ass
                    Color[] cl = (from profile in Profiles select profile.Color).ToArray();

                    Vector2 pos = new Vector2(x, drawY);
                    DTUtils.SweepColorOverString(line.Text, cl, pos, 7f);
                }
                else
                {
                    ChatManager.DrawColorCodedStringWithShadow(
                        Main.spriteBatch,
                        FontAssets.MouseText.Value,
                        line.Text,
                        new Vector2(x, drawY),
                        line.OverrideColor ?? Color.White,
                        0f,
                        Vector2.Zero,
                        Vector2.One);
                }

                drawY += size.Y;
            }

            return false;
        }



        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            for (int i = 0; i < Profiles.Count; i++)
            {
                if (!recipe.HasIngredient(Profiles[i].ItemType))
                {
                    recipe.AddIngredient(Profiles[i].ItemType);
                }
            }
                
            recipe.AddIngredient<Vesper>(16)
            .AddIngredient(ItemID.GoldBar, 18)
            .AddIngredient<LifeEcho>(100)
            .AddIngredient(ItemID.SoulofFright, 12)
            .AddIngredient(ItemID.SoulofSight, 12)
            .AddIngredient(ItemID.SoulofMight, 12)
            .AddIngredient(ItemID.SoulofLight, 12)
            .AddIngredient(ItemID.SoulofNight, 12)
            .AddTile(TileID.MythrilAnvil)
            .Register();
        }
    }
}