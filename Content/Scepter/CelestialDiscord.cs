using System.Linq;
using BreadLibrary.Core.Graphics.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib.Content.Helpers;
using OpusLib.Content.Particles;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using static InnoVault.VaultUtils.ItemDropScanner;

namespace Talid.Content.Scepter
{
    public class CelestialDiscord : ScepterItem
    {
        public override int Width => 52;
        public override int Height => 52;

  

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            base.SetDefaults();



            ShootDMG = 200;
            ShootCrit = 10;
            ThrowCrit = 18;
            KB = 15;
            AdditiveValue = Item.sellPrice(silver: 80);
            Rarity = ModContent.RarityType<IncarnadineRarity>();

            ShootID = ModContent.ProjectileType<SolarDart>();
            ThrowID = ModContent.ProjectileType<CelestialDiscordThrown>();

            ShootSound = new SoundStyle("Talid/Assets/Audio/Corpse/TeleportSetPosition") with { PitchVariance = 0.4f, MaxInstances = 0 };
            ThrowSound = new SoundStyle("Talid/Assets/Audio/HellWeaponDash", 3) with { PitchVariance = 0.4f, MaxInstances = 0 };

            base.SetDefaults();
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            base.ModifyShootStats(player, ref position, ref velocity, ref type, ref damage, ref knockback);
            var Player = player.GetModPlayer<CelestialDiscordPlayer>();

            if (player.altFunctionUse == 2)
            {
                type = ModContent.ProjectileType<CelestialDiscordThrown>();
            }
            if (player.altFunctionUse != 2)
            {
                if (Player.CanCharge)
                {
                    type = Main.rand.Next(new int[] { type, ModContent.ProjectileType<VortexDart>(), ModContent.ProjectileType<StardustDartBig>(), ModContent.ProjectileType<NebulaFlameSpawner>() });
                }
                else
                {
                    SoundEngine.PlaySound(SoundID.Item82 with { Pitch = MathHelper.Lerp(0f, 0.5f, Player.Normalized), Volume = 2f });
                    type = Main.rand.Next(new int[] { ModContent.ProjectileType<FusionBlastDart>(), ModContent.ProjectileType<FusionHighVelocityDart>(), ModContent.ProjectileType<FusionSplittingDart>(), ModContent.ProjectileType<FusionFlameSpawner>() });
                    damage = (int)(damage * 1.8f);
                    if (Player.Charge > 0 && player.altFunctionUse != 2)
                    {
                        Player.Charge--;
                    }
                }
            }
        }

       
        public override void UpdateInventory(Player player)
        {
            

           
            base.UpdateInventory(player);
        }

        public override bool? UseItem(Player player)
        {

            return base.UseItem(player);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 16)
                .AddIngredient(ItemID.FragmentVortex, 8)
                .AddIngredient(ItemID.FragmentStardust, 8)
                .AddIngredient(ItemID.FragmentSolar, 8)
                .AddIngredient(ItemID.FragmentNebula, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }

    public class CelestialDiscordPlayer : ModPlayer
    {
        public int Charge = 0;
        public int ChargeIncrementInterval = 0;
        public bool CanCharge = true;
        public float Normalized => (float)Charge / 100f;
        bool f1 = false;

        public bool Active = false;

        public override void UpdateDead()
        {
            Charge = 0;
            ChargeIncrementInterval = 0;
        }

        public override void PostUpdateMiscEffects()
        {
            Active = Player.HeldItem.ModItem is CelestialDiscord;

            if (Active)
            {
                if (BarOpacity < 1f)
                {
                    BarOpacity += 0.02f;
                }

                if (ChargeIncrementInterval > 0)
                {
                    ChargeIncrementInterval--;
                }

                if (Charge >= 100)
                {
                    if (!f1)
                    {
                        SoundEngine.PlaySound(DTAssetLib.Impacts.KCrystalConsume, Player.Center);

                        BloomRingSharp Ring = new();
                        Ring.Prepare(Player.MountedCenter, Vector2.Zero, ColorLib.CelestialGradient, 0.3f, 0.01f, 1f, BlendState.Additive);
                        ParticleEngine.Particles.Add(Ring);

                        for (int i = 0; i < 14; i++)
                        {
                            StarParticle star = new();
                            star.Initialize(Player.MountedCenter, Main.rand.NextVector2Circular(2f, 2f), ColorLib.CelestialGradient, 1f);
                            ParticleEngine.Particles.Add(star);
                        }

                        CanCharge = false;
                        f1 = true;
                    }
                }
                else
                {

                    if (Charge <= 0)
                    {
                        CanCharge = true;
                    }
                    f1 = false;
                }

            }
            else
            {

                if (BarOpacity > 0f)
                {
                    BarOpacity -= 0.02f;
                }
            }
        }


        public float BarOpacity = 0f;
        public static DrawData[] GetBarData(Player player, Color[] BackColors, Color[] FrontColors)
        {
            DrawData backdata = new();
            if (player == null || player.whoAmI < 0 || player.whoAmI > Main.maxPlayers)
            {
                return null;
            }

            if (player.TryGetModPlayer<CelestialDiscordPlayer>(out var discord))
            {

                if (discord == null)
                {
                    return null;
                }


                backdata.texture = DTAssetLib.LongBarback.Value;
                backdata.position = (player.MountedCenter + new Vector2(0f, 30f)) - Main.screenPosition;
                backdata.sourceRect = null;
                backdata.rotation = 0f;
                backdata.color = OpusColorUtils.MultiLerp(discord.Normalized, BackColors) * discord.BarOpacity;
                backdata.origin = DTAssetLib.LongBarback.Value.Size() / 2;
                backdata.scale = new Vector2(1f, 0.5f);

                DrawData frontdata = new();
                frontdata.texture = DTAssetLib.LongBarfront.Value;
                frontdata.position = (player.MountedCenter + new Vector2(0f, 30f)) - Main.screenPosition;
                frontdata.sourceRect = null;
                frontdata.rotation = 0f;
                frontdata.color = OpusColorUtils.MultiLerp(discord.Normalized, FrontColors) * discord.BarOpacity;
                frontdata.origin = DTAssetLib.LongBarback.Value.Size() / 2;
                frontdata.scale = new Vector2((discord.Normalized), 0.5f);

                return [backdata, frontdata];
            }
            else
            {
                return null;
            }
        }
    }

    public class CelestialDiscordDrawLayer : PlayerDrawLayer
    {
        public override Position GetDefaultPosition()
        {
            return new AfterParent(PlayerDrawLayers.BeetleBuff);
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            bool nullcheck = CelestialDiscordPlayer.GetBarData(Main.LocalPlayer, [ColorLib.CelestialGradient.Darken(0.7f), ColorLib.CelestialGradient.Darken(0.6f), ColorLib.CelestialGradient.Darken(0.5f), ColorLib.CelestialGradient.Darken(0.4f)], [ColorLib.CelestialGradient.Darken(0.3f), ColorLib.CelestialGradient.Darken(0.2f), ColorLib.CelestialGradient.Darken(0.1f), ColorLib.CelestialGradient]) == null;
            if (drawInfo.shadow == 0 && !nullcheck)
            {
                drawInfo.DrawDataCache.Add(CelestialDiscordPlayer.GetBarData(Main.LocalPlayer, [ColorLib.CelestialGradient.Darken(0.7f), ColorLib.CelestialGradient.Darken(0.6f), ColorLib.CelestialGradient.Darken(0.5f), ColorLib.CelestialGradient.Darken(0.4f)], [ColorLib.CelestialGradient.Darken(0.3f), ColorLib.CelestialGradient.Darken(0.2f), ColorLib.CelestialGradient.Darken(0.1f), ColorLib.CelestialGradient])[0]);
                drawInfo.DrawDataCache.Add(CelestialDiscordPlayer.GetBarData(Main.LocalPlayer, [ColorLib.CelestialGradient.Darken(0.7f), ColorLib.CelestialGradient.Darken(0.6f), ColorLib.CelestialGradient.Darken(0.5f), ColorLib.CelestialGradient.Darken(0.4f)], [ColorLib.CelestialGradient.Darken(0.3f), ColorLib.CelestialGradient.Darken(0.2f), ColorLib.CelestialGradient.Darken(0.1f), ColorLib.CelestialGradient])[1]);
            }
        }
    }

    public class CelestialDiscordChargeBar : UIState
    {
        private UIElement area;
        private Asset<Texture2D> barFront;
        private Asset<Texture2D> barBack;
        public override void OnInitialize()
        {
            area = new UIElement();
            area.HAlign = 0.5f;
            area.VAlign = 0.57f;
            area.Top.Set(50, 0f);
            area.Width.Set(182, 0f);
            area.Height.Set(60, 0f);

            barBack = DTAssetLib.LongBarback;
            barFront = DTAssetLib.LongBarfront;
            Append(area);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {

            if (!Main.LocalPlayer.GetModPlayer<CelestialDiscordPlayer>().Active)
                return;

            base.Draw(spriteBatch);
        }


        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch);

            if (Main.LocalPlayer.TryGetModPlayer<CelestialDiscordPlayer>(out var C))
            {

                //Main.EntitySpriteDraw(CelestialDiscordPlayer.GetBarData(Main.LocalPlayer, [ColorLib.CelestialGradient.Darken(0.7f), ColorLib.CelestialGradient.Darken(0.6f), ColorLib.CelestialGradient.Darken(0.5f), ColorLib.CelestialGradient.Darken(0.4f)], [ColorLib.CelestialGradient.Darken(0.3f), ColorLib.CelestialGradient.Darken(0.2f), ColorLib.CelestialGradient.Darken(0.1f), ColorLib.CelestialGradient])[0] with { position = area.GetDimensions().Position()});
                //Main.EntitySpriteDraw(CelestialDiscordPlayer.GetBarData(Main.LocalPlayer, [ColorLib.CelestialGradient.Darken(0.7f), ColorLib.CelestialGradient.Darken(0.6f), ColorLib.CelestialGradient.Darken(0.5f), ColorLib.CelestialGradient.Darken(0.4f)], [ColorLib.CelestialGradient.Darken(0.3f), ColorLib.CelestialGradient.Darken(0.2f), ColorLib.CelestialGradient.Darken(0.1f), ColorLib.CelestialGradient])[1]);
            }
        }


        public override void Update(GameTime gameTime)
        {
     

            base.Update(gameTime);
        }

    }
}