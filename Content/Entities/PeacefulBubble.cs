using System;
using System.Collections.Generic;
using Humanizer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Talid.Content.Entities
{
    public class PeacefulBubble : ModNPC
    {
        public int ItemType = -1;
        public int ItemStack = 1;
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Hide = true
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
                new FlavorTextBestiaryInfoElement(DTUtils.GetModNPCLocalizationEntry(this, 1)),
            });
        }

        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 32;
            NPC.damage = 0;
            NPC.defense = 5;
            NPC.lifeMax = 50;
            NPC.noGravity = true;
            NPC.damage = 0;
            NPC.aiStyle = NPCAIStyleID.Firefly;
            NPC.lavaImmune = true;
            NPC.noTileCollide = false;
            NPC.knockBackResist = 0.9f;
            NPC.HitSound = SoundID.Item85;
            NPC.DeathSound = SoundID.Item87;

            IndividualMultiplier = Main.rand.NextFloat(0.6f, 1f);
            
            int index = Main.rand.Next(PeacefulBubbleSystem.PotentialItems.Count);
            ItemType = PeacefulBubbleSystem.PotentialItems[index].Item1;
            ItemStack = PeacefulBubbleSystem.PotentialItems[index].Item2;
           
        }

        int time = 0;
        float IndividualMultiplier = 1f;
        Vector2 Squish = Vector2.One;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            time++;
            float tX = MathF.Sin((time * 0.07f) * IndividualMultiplier) * 0.5f + 0.5f;
            float tY = MathF.Sin(((time * 0.07f) * IndividualMultiplier) + 2) * 0.5f + 0.5f;
            float sinX = MathHelper.Lerp(1f, 1.5f, tX);
            float sinY = MathHelper.Lerp(1f, 1.5f, tY);

            Squish = new Vector2(sinX, sinY);

            SpriteEffects effects = SpriteEffects.None;
            var Tex = TextureAssets.Npc[NPC.type].Value;

            var ItemTex = ItemType != -1 ? TextureAssets.Item[ItemType].Value : ModContent.Request<Texture2D>(DTAssetLib.ExtrasPath + "/PeacefulBubbleUnknownItem").Value;

            if (!NPC.IsABestiaryIconDummy)
            {
                Main.EntitySpriteDraw(ItemTex, NPC.Center - screenPos, null, Color.White * 0.8f, NPC.rotation, ItemTex.Size() / 2, ItemTex.ScaleRingTextureToMatchRadius(32f, (int)(ItemTex.Size().Length() / 2)) * 0.5f, effects, 0);
                if (ItemStack > 1f)
                {
                    Utils.DrawBorderString(spriteBatch, ItemStack.ToString(), NPC.Center + new Vector2(8, 8) - screenPos, Color.White, 0.6f, 0.5f, 0.5f);
                }


                Main.EntitySpriteDraw(Tex, NPC.Center - screenPos, null, Color.White, NPC.rotation, Tex.Size() / 2, Squish * NPC.scale, effects, 0);
            }
            else
            {
                Main.EntitySpriteDraw(Tex, NPC.Center, null, Color.White, NPC.rotation, Tex.Size() / 2, Squish * NPC.scale, effects, 0);
            }

            return false;
        }


        int DeathTime = 0;
        public override void AI()
        {
            Lighting.AddLight(NPC.Center, Color.Teal.ToVector3() * 2f);

            foreach (NPC n in Main.ActiveNPCs)
            {
                if (n.type == Type & n != NPC)
                {
                    if (NPC.Distance(n.Center) < 38)
                    {
                        NPC.velocity += NPC.DirectionFrom(n.Center) * 2f;
                    }
                }
            }

            if (NPC.wet || Main.dayTime)
            {
                NPC.velocity.Y += -0.4f;

                if (Main.dayTime)
                {
                    NPC.velocity.X += 0.01f * NPC.direction;
                    DeathTime++;


                    if (DeathTime > 120)
                    {
                        NPC.active = false;
                    }
                }
            }
        }

        public override void OnSpawn(IEntitySource source)
        {
            
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            var sys = ModContent.GetInstance<PeacefulBubbleSystem>();
            if (spawnInfo.Player.ZoneBeach && sys.BubbleNight)
            {
                return 0.6f;   
            }

            return 0f;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life > 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.UltraBrightTorch);
                    dust.velocity = dust.position.DirectionFrom(NPC.Center) * Main.rand.NextFloat(1f, 2f);
                    dust.noGravity = true;
                    dust.scale = Main.rand.NextFloat(0.3f, 0.6f);
                }
            }
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 5; i++)
                {
                    Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.UltraBrightTorch);
                    dust.velocity = dust.position.DirectionFrom(NPC.Center) * Main.rand.NextFloat(1f, 2f);
                    dust.noGravity = true;
                    dust.scale = Main.rand.NextFloat(0.3f, 0.6f);
                }

                for (int i = 0; i < 3; i++)
                {
                    Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.UltraBrightTorch);
                    dust.velocity = dust.position.DirectionFrom(NPC.Center) * Main.rand.NextFloat(2f, 3.6f);
                    dust.noGravity = true;
                }

                if (ItemType != -1)
                {
                    Item.NewItem(NPC.GetSource_Death(), NPC.Hitbox, ItemType, ItemStack);
                }
                else
                {
                    Item.NewItem(NPC.GetSource_Death(), NPC.Hitbox, ItemID.AngelStatue, 1);
                }
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {

        }
    }
}