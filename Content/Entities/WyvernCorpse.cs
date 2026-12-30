
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.Graphics.Spritebatch;
using BreadLibrary.Core.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Helpers;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.Light;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Entities
{
    [AutoloadBossHead]

    /*
    __/\\\________/\\\______/\\\_        
     _\/\\\_____/\\\//___/\\\\\\\_       
      _\/\\\__/\\\//_____\/////\\\_      
       _\/\\\\\\//\\\_________\/\\\_     
        _\/\\\//_\//\\\________\/\\\_    
         _\/\\\____\//\\\_______\/\\\_   
          _\/\\\_____\//\\\______\/\\\_  
           _\/\\\______\//\\\_____\/\\\_ 
            _\///________\///______\///_  
    https://symboldb.org/font-generator/big/
    */


    public class WyvernCorpseHead : ModNPC
    {
        public enum attackType
        {
            Follow,
            BloodBombs,
            Organs,
            CrystalBombMatrix,
            ChargeLaserOrb,
            MagicTeeth,
            OrganCircle,
            Nodes,
            Enraged
        }


        # region Sounds
        public SoundStyle Roar = new SoundStyle("Talid/Assets/Audio/Corpse/CorpseRoar1") with { PitchVariance = 1.0f, MaxInstances = 0 };
        public SoundStyle Kill = new SoundStyle("Talid/Assets/Audio/Corpse/Enrage") with { PitchVariance = 1.0f, Volume = 4 };
        public SoundStyle Teeth = new SoundStyle("Talid/Assets/Audio/Corpse/ToothShoot") with { PitchVariance = 1.0f };
        public SoundStyle TeleportSetPosition = new SoundStyle("Talid/Assets/Audio/Corpse/TeleportSetPosition") with { PitchVariance = 1.0f };
        public SoundStyle Attack = new SoundStyle("Talid/Assets/Audio/Corpse/Attack", 10) with { PitchVariance = 1.0f, MaxInstances = 0 };
        public SoundStyle NodeSpawnSound = new SoundStyle("Talid/Infernum/Assets/Audio/WyvernCorpseIntroFinish") with { PitchVariance = 1f, MaxInstances = 0 };
        public SoundStyle Kill2 = new SoundStyle("Talid/Assets/Audio/Corpse/DespRoar");
        public SoundStyle Desperation = new SoundStyle("Talid/Assets/Audio/Corpse/Desperation");

        #endregion

        #region Data Values

        // Drawcode
        int Frame = 0;
        int EternityScrollX = 0;
        int EternityScrollY = 0;
        public Asset<Texture2D> texture;
        public Asset<Texture2D> Glowtexture;
        float RingOpacity = 0f;
        float FlashOpacity = 1f;

        public int BestiaryTime = 0;

        //Nodes
        public bool HasTriggeredNodes = false;
        public bool anyNodesAlive;
        public int nodeCount;
        public List<NPC> iNodes;
        public int[] NodeShakeTimers;
        public float[] NodeShakeMaxX;
        public float[] NodeShakeMaxY;

        //AI
        public bool flag = false;
        public attackType CurrentAttack = attackType.Follow;
        public bool SpawnFlag = false;
        public bool invulnerableFromNodes => anyNodesAlive;
        public bool invulnerableFromAttack => CurrentAttack == attackType.CrystalBombMatrix;
        public bool shouldBeInvisible => invulnerableFromAttack;
        public bool SoundFlag1 = false;
        public int AITimer = 0;
        bool UsesRegularAI = true;
        public Vector2 Center;
        public int DeathInterval = 10;
        public List<NPC> BodySegments = new List<NPC>();
        public int bodySegmentHolder = 0;
        bool HasShedBlisters = false;
        bool HasSpawnedOrb = false;
        int PostCrystalWaitTime = 0;
        int ToothRoundCount = 0;
        float OrganSpinRotOff = 0f;
        bool OrganSpinRecordPlayer = false;
        Vector2 OrganSpinCenter;
        int OrganSpinSpawnCount = 0;
        Projectile[] EternityHeadBeams;
        float EternityHeadBeamWarningOpacity = 0f;
        float NeedleOffset = 0f;
        Vector2 StoredCenter = Vector2.Zero;
        public float StoredVolume = 1f;
        int IdleTime = 240;
        int BombTime => IdleTime + ((TalidMod.EternityIsActive || TalidMod.DeathIsActive) ? 600 : 360);
        int OrganTime => BombTime + ((TalidMod.EternityIsActive || TalidMod.DeathIsActive) ? 600 : 360);
        int MatrixTime => OrganTime + ((TalidMod.EternityIsActive || TalidMod.DeathIsActive) ? 30 * 60 : 360);
        Player player => Main.player[NPC.target];
        public float LifeProgress => NPC.life / (float)NPC.lifeMax;
        public int organSegmentIndex = 0;
        public int NumBombs = 0;
        int DeathTimer = 0;
        public bool CanDie = false;



        // Hit effects
        int NumCrimstoneDusts = 0;
        int NumSoulParticles = 0;
        int NumBoneDusts = 0;


        #endregion

        #region Loading
        public void immunities()
        {
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<HaepiensBlizzard>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<HaepiensInferno>()] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.OnFire] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.OnFire3] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.CursedInferno] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn2] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Bleeding] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Dazed] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Electrified] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frozen] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Oiled] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.ShadowFlame] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Slimed] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.SoulDrain] = true;
        }

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers()
            {

            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);

            immunities();

            Main.npcFrameCount[Type] = 6;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheCrimson,
                new FlavorTextBestiaryInfoElement(DTUtils.GetModNPCLocalizationEntry(this, 1)),
                new FlavorTextBestiaryInfoElement(DTUtils.GetModNPCLocalizationEntry(this, 2)),
            });
        }

        #endregion

        #region Init

        public override void SetDefaults()
        {
            NPC.width = 40;
            NPC.height = 40;

            NPC.aiStyle = NPCAIStyleID.Worm;

            NPC.damage = 70;
            NPC.defense = 15;
            NPC.lifeMax = 420000;

            if (DTUtils.CalamityBossRushActive())
            {
                NPC.lifeMax = 1000000;
                NPC.defense = 50;
            }

            NPC.noGravity = true;
            NPC.noTileCollide = true;


            //NPC.DeathSound = Kill;
            NPC.boss = true;

            NPC.knockBackResist = 0.0f;
            NPC.rarity = 5;
            NPC.npcSlots = 20f;

            NPC.netAlways = true;
            NPC.netUpdate = true;
            NPC.netID = ModContent.NPCType<WyvernCorpseHead>();
            NPC.BossBar = ModContent.GetInstance<CrimsonBossBar>();

            NPC.value = Item.buyPrice(platinum: 1, gold: 15, silver: 75);

            HasShedBlisters = false;
        }


        public override void OnSpawn(IEntitySource source)
        {
            FablesTitleCardSystem.RegisterFablesBossIntro(FablesTitleCardSystem.WyvernCorpseTitle.Name, FablesTitleCardSystem.WyvernCorpseTitle.Title, 180, true, ColorLib.IchorCrystalGradient, ColorLib.IchorCrystalGradient, ColorLib.Soul, ColorLib.Soul, FablesTitleCardSystem.WyvernCorpseTitle.MusicTitle, FablesTitleCardSystem.WyvernCorpseTitle.MusicArtist);

            SoulSky.Activate();
            SunlightModification.Reset();
        }



        #endregion

        public override bool CheckActive()
        {
            return false;
        }


        public void NoDamageEffects()
        {
            if (shouldBeInvisible)
            {
                //Fade out
                if (NPC.Opacity > 0)
                {
                    NPC.Opacity -= 0.05f;
                }

            }
            else
            {
                //Fade in
                if (NPC.Opacity < 1)
                {
                    NPC.Opacity += 0.05f;
                }
            }
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
        {
            scale = 1f;
            return new bool?();
        }

        #region Drawcode
        public override void FindFrame(int frameHeight)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                return;
            }

            float Progress = NPC.life / (float)NPC.lifeMax;
            Frame = (int)MathHelper.Lerp(5, 0, Progress);


            NPC.frame.Y = Frame * frameHeight;
        }

     
        public void SetTex()
        {
            if (!flag)
            {
                if (TalidMod.MasochistIsActive)
                {

                    texture = NPC.GetMasoTexture("Talid/Content/Entities/MasoMode", "WyvernCorpseHead");
                    Glowtexture = NPC.GetMasoTexture("Talid/Content/Entities/MasoMode", "WyvernCorpseHead");

                }
                else
                {
                    texture = TextureAssets.Npc[Type];
                    Glowtexture = ModContent.Request<Texture2D>($"{Texture}_Glow", AssetRequestMode.AsyncLoad);
                }
                flag = true;
            }
        }

        
        void BestiaryAnim(SpriteBatch spriteBatch)
        {
            //This is derived from the Calamity Mod worm bestiary code, but is original, and is founded on an understanding of how it works, demonstrated by my annotations.
            BestiaryTime++;
            SetTex();
            Texture2D HeadTex = TalidMod.MasochistIsActive ? ModContent.Request<Texture2D>("Talid/Content/Entities/WyvernCorpseHead_Bestiary_Maso").Value : ModContent.Request<Texture2D>("Talid/Content/Entities/WyvernCorpseHead_Bestiary").Value;
            Texture2D BodyTex = TalidMod.MasochistIsActive ? ModContent.Request<Texture2D>("Talid/Content/Entities/WyvernCorpseBody1_Bestiary_Maso").Value : ModContent.Request<Texture2D>("Talid/Content/Entities/WyvernCorpseBody1_Bestiary").Value;


            if (TalidMod.EternityIsActive)
            {
                EternityScrollX += 4;
                EternityScrollY += 2;

                float GlobalOpacity = DTConfig.instance.PhotosensitivityMode ? 0.3f : 1f;

                Main.EntitySpriteDraw(DTAssetLib.Circle.Value, NPC.Center, null, (ColorLib.Soul3), 0f, DTAssetLib.Circle.Value.Size() / 2, 1f, SpriteEffects.None, 0f);

                Main.EntitySpriteDraw(DTAssetLib.Vingette2.Value, player.Center, null, Color.White with { A = 0 } * GlobalOpacity, 0f, DTAssetLib.Vingette2.Value.Size() / 2, 1.5f, SpriteEffects.None, 0f);

                var Cap = spriteBatch.Capture();

                spriteBatch.End();

                Cap.SamplerState = SamplerState.PointWrap;

                spriteBatch.Begin(Cap);

                Main.EntitySpriteDraw(DTAssetLib.Square.Value, NPC.Center, new Rectangle((int)(EternityScrollX * 1.1f), (int)(EternityScrollY * 1.1f), Main.screenWidth, Main.screenHeight), (ColorLib.Soul3.Darken(0.7f)) * GlobalOpacity, 0f, DTAssetLib.TilableNoise(3).Value.Size() / 2, 40f, SpriteEffects.None, 0f);

                //Why do you use noise 3 for noise 10's drawing?
                //I don't know, but doing it any other way causes it to not fit properly on the screen without needing to scale up the texture further, and I like the scale it's at.
                Main.EntitySpriteDraw(DTAssetLib.TilableNoise(10).Value, NPC.Center, new Rectangle(EternityScrollX, EternityScrollY, Main.screenWidth, Main.screenHeight), (ColorLib.Soul3 with { A = 0 } * 0.5f) * GlobalOpacity, 0f, DTAssetLib.TilableNoise(3).Value.Size() / 2, 3f, SpriteEffects.None, 0f);
                Main.EntitySpriteDraw(DTAssetLib.TilableNoise(10).Value, NPC.Center, new Rectangle((int)(EternityScrollX * 1.2f), (int)(EternityScrollY * 1.2f), Main.screenWidth, Main.screenHeight), (ColorLib.Soul2 with { A = 0 } * 0.35f) * GlobalOpacity, 0f, DTAssetLib.TilableNoise(3).Value.Size() / 2, 3f, SpriteEffects.None, 0f);
                Main.EntitySpriteDraw(DTAssetLib.TilableNoise(10).Value, NPC.Center, new Rectangle((int)(EternityScrollX * 1.1f), (int)(EternityScrollY * 1.1f), Main.screenWidth, Main.screenHeight), (Color.White with { A = 0 } * 0.75f) * GlobalOpacity, 0f, DTAssetLib.TilableNoise(3).Value.Size() / 2, 3f, SpriteEffects.None, 0f);
            }

            //The basis of the worm wiggle is all just Sine and Cosine.
            //Getting the sine of an incrementing number returns an oscillating value between 1 and -1.

            //Getting the sine of the incrementing number multiplied by a modifier value such as AnimSpeed will
            //produce the same motion at a different speed, since you are changing the speed at which the number increments.

            //To increase the amplitude of the sine wave, you simply multiply it by the absolute value of the desired amplitude.
            //In this case, the amplitude is 25, so the resulting sine value will oscillate between 25 and -25.

            //As can be seen, this oscillating value is best fit to be the Y offset for the position of a body segment.

            float Amplitude = 25f;
            float AnimSpeed = 0.02f;
            float RotStrength = 0.4f;

            float HeadSpeed = 0.6f;
            float HeadY = MathF.Sin((BestiaryTime) * AnimSpeed) * Amplitude;

            float BodyLag = -35f;

            //This code runs the body and is a rehash of the head code. Go read the below code first.
            for (int i = 4; i > 0; i--)
            {
                //The trickiness to overcome with the segment rotation is getting them to follow the oscillation the same but at different times.

                //Seeing as we know that an incrementing number produces a wave of a certain period, if we add to the incremented value without changing how fast it increments,
                //we should be able to shift the period of the wave.

                float BodyY = MathF.Sin((BestiaryTime + (BodyLag * i)) * AnimSpeed) * Amplitude;


                float BodyRot = -MathHelper.PiOver2 - MathF.Cos((BestiaryTime + ((BodyLag) * i)) * AnimSpeed) * MathHelper.PiOver4 * RotStrength;

                Main.EntitySpriteDraw(BodyTex, NPC.Center + new Vector2(-20 + (40 * i), BodyY), null, Color.White, BodyRot, BodyTex.Size() / 2, NPC.scale, SpriteEffects.FlipHorizontally);
            }



            //But we come to a problem when we reach the head rotation.
            //If we attempt to use Sine for our head rotation, it will have the angle we want sometimes, and won't have it other times.
            //Go to a graphing calculator like Desmos to understand.

            //If you make variable T the Sine of X, and variable K the Cosine of X, you will seethat they are slightly offset from one another.
            //They don't cancel eachother out in terms of positioning, since they have the same frequency.

            //That aside (that was more for me because I lack a fundamental understanding of what trig functions actually do),
            //Cosine is needed to make the segment rotate the way we want. In this case it is the head.

            //The first component, -MathHelper.PiOver2, is to put our texture in the right rotation, since it normally faces upwards.
            //Much like Sine, getting the Cosine of an incrementing number will give us an oscillating value, but we aren't using it for a coordinate position.

            //Instead, we multiply it by a base value of MathHelper.PiOver4. You can use any value as the base, but if you want the calamity look, you use MathHelper.PiOver4.
            //What does this give you? An oscillation between MathHelper.PiOver4 and -MathHelper.PiOver4.

            //This can be used as-is, but you may notice it is rather steep. A simple multiplier on how far it oscillates is enough to keep it within the bounds of your liking.
            float HeadRot = -MathHelper.PiOver2 - MathF.Cos((BestiaryTime - HeadSpeed) * AnimSpeed) * MathHelper.PiOver4 * RotStrength;

            Main.EntitySpriteDraw(HeadTex, NPC.Center + new Vector2(-40, HeadY), null, Color.White, HeadRot, HeadTex.Size() / 2, NPC.scale, SpriteEffects.FlipHorizontally);


            spriteBatch.ResetToDefaultUI();
        }

        void DrawSky(SpriteBatch spriteBatch)
        {
            
        }

        void DrawBarrierRing()
        {
            if (CurrentAttack == attackType.OrganCircle)
            {
                if (RingOpacity < 1)
                {
                    RingOpacity += 0.05f;
                }
            }
            else
            {
                if (RingOpacity > 0)
                {
                    RingOpacity -= 0.05f;
                }
            }

            Main.EntitySpriteDraw(DTAssetLib.BarrierRing.Value, OrganSpinCenter - Main.screenPosition, null, ((TalidMod.EternityIsActive || TalidMod.DeathIsActive) ? ColorLib.Soul with { A = 0 } : Color.Red with { A = 0 }) * RingOpacity, -OrganSpinRotOff, DTAssetLib.BarrierRing.Value.Size() / 2, DTAssetLib.BarrierRing.Value.ScaleRingTextureToMatchRadius(anyNodesAlive ? 1700 : 1000, 1300), SpriteEffects.None, 0);

        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                BestiaryAnim(spriteBatch);
                return false;
            }

            if ((TalidMod.EternityIsActive || TalidMod.DeathIsActive) && !DTUtils.CalamityBossRushActive())
            {
                DrawSky(spriteBatch);
               
            }

            DrawBarrierRing();

            SetTex();

            Vector2 origin = NPC.frame.Size() * 0.5f;

            Vector2 drawPos = new Vector2(NPC.position.X - Main.screenPosition.X + (NPC.width / 2) - texture.Value.Width * NPC.scale / 2f + origin.X * NPC.scale, NPC.position.Y - Main.screenPosition.Y + NPC.height - (texture.Value.Height / 6) * NPC.scale + 4f + origin.Y * NPC.scale + 56f);

            if (anyNodesAlive)
            {
                //Opus.DrawNPCShadowsRotating(NPC, 6, ColorLib.Ichor);

                float rotationOffset = 0.3f * NPC.direction;
                DrawHealingShadow(NPC, new Vector2(0f, 6), drawPos, ColorLib.Ichor, rotationOffset);
                DrawHealingShadow(NPC, new Vector2(0f, 0f - 6), drawPos, ColorLib.Ichor, rotationOffset);
                DrawHealingShadow(NPC, new Vector2(6, 0f), drawPos, ColorLib.Ichor, rotationOffset);
                DrawHealingShadow(NPC, new Vector2(0f - 6, 0f), drawPos, ColorLib.Ichor, rotationOffset);
            }

            Main.EntitySpriteDraw(DTAssetLib.MiscSparkle144.Value, NPC.Center - Main.screenPosition, null, ColorLib.Soul3 with { A = 0 } * EternityHeadBeamWarningOpacity, NPC.rotation + MathHelper.PiOver2, DTAssetLib.MiscSparkle144.Value.Size() / 2, new Vector2(1f, 9f), SpriteEffects.None, 0);


            SpriteEffects effects = SpriteEffects.None;
            if (NPC.spriteDirection == 1)
            {
                effects = SpriteEffects.FlipHorizontally;
            }
            if (!TalidMod.MasochistIsActive)
            {
                spriteBatch.Draw(texture.Value, NPC.Center - screenPos, NPC.frame, drawColor * NPC.Opacity, NPC.rotation, origin, NPC.scale, effects, 0f);
                spriteBatch.Draw(Glowtexture.Value, NPC.Center - screenPos, NPC.frame, Color.White * NPC.Opacity, NPC.rotation, origin, NPC.scale, effects, 0f);
            }
            else
            {
                spriteBatch.Draw(texture.Value, NPC.Center - screenPos, null, drawColor * NPC.Opacity, NPC.rotation, texture.Value.Size() / 2, NPC.scale, effects, 0f);
                spriteBatch.Draw(Glowtexture.Value, NPC.Center - screenPos, null, Color.White * NPC.Opacity, NPC.rotation, texture.Value.Size() / 2, NPC.scale, effects, 0f);
            }
            return false;
        }


        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            base.PostDraw(spriteBatch, screenPos, drawColor);


        }


        #endregion



        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((int)CurrentAttack);
            writer.Write(anyNodesAlive);
            writer.Write7BitEncodedInt(AITimer);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            CurrentAttack = (attackType)reader.ReadInt32();
            anyNodesAlive = reader.ReadBoolean();
            AITimer = reader.Read7BitEncodedInt();
        }

        public override void DrawBehind(int index)
        {

        }

   

        void ModifyHitDustAmounts()
        {
            float Progress = NPC.life / (float)NPC.lifeMax;

            float FirstQuarterProgress = NPC.life / (float)NPC.lifeMax / 4;
            float LastQuarterProgress = NPC.life / (float)NPC.lifeMax * 0.75f;

            //Crimstone dusts stop appearing below 25% health.
            if (Progress > 0.25f)
            {
                NumCrimstoneDusts = (int)MathHelper.Lerp(3, 0, FirstQuarterProgress);
            }
            else
            {
                NumSoulParticles = (int)MathHelper.Lerp(8, 0, LastQuarterProgress);
            }

            //Bone dusts increase throughout the fight.
            NumBoneDusts = (int)MathHelper.Lerp(1, 3, Progress);

        }


        public override void HitEffect(NPC.HitInfo hit)
        {
            if (!TalidMod.MasochistIsActive)
            {
                float Progress = LifeProgress;

                if (Progress > 0.5f)
                {
                    SoundEngine.PlaySound(SoundID.Tink with { Pitch = -0.6f, PitchVariance = 0.4f }, NPC.Center);
                    if (!DTOptimizationsConfig.instance.DisableExcessDusts)
                    {
                        for (int i = 0; i < NumCrimstoneDusts; i++)
                        {
                            Dust.NewDust(Main.rand.NextVector2FromRectangle(NPC.Hitbox), 20, 20, DustID.Crimstone, Main.rand.NextFloat(-1, 1), Main.rand.NextFloat(-1, 1), 0, default, 2);
                        }
                    }
                }
                if (Progress < 0.5f && Progress > 0.25f)
                {
                    SoundEngine.PlaySound(SoundID.DD2_SkeletonHurt with { Pitch = 0.6f, PitchVariance = 0.2f }, NPC.Center);
                    if (!DTOptimizationsConfig.instance.DisableExcessDusts)
                    {
                        for (int i = 0; i < NumBoneDusts; i++)
                        {
                            Dust.NewDust(Main.rand.NextVector2FromRectangle(NPC.Hitbox), 20, 20, DustID.Bone, Main.rand.NextFloat(-1, 1), Main.rand.NextFloat(-1, 1), 0, default, 2);
                        }
                    }
                }
                if (Progress < 0.25f)
                {
                    SoundEngine.PlaySound(SoundID.DD2_PhantomPhoenixShot with { Pitch = 0.6f, PitchVariance = 0.2f }, NPC.Center);

                    if (!DTOptimizationsConfig.instance.DisableExcessDusts)
                    {

                        for (int i = 0; i < NumSoulParticles; i++)
                        {
                            PointGlowPreMultiplied SoulParticle = new();
                            SoulParticle.Initialize(Main.rand.NextVector2FromRectangle(NPC.Hitbox), new Vector2(Main.rand.NextFloat(-1, 1), Main.rand.NextFloat(-1, 1)), ColorLib.Soul, 1f, 120);
                            ParticleEngine.Particles.Add(SoulParticle);
                        }
                    }
                }


                if (Progress <= 0.001f)
                {
                    SoundEngine.PlaySound(DTAssetLib.Impacts.DreamHit, NPC.Center);


                    for (int i = 0; i < 10; i++)
                    {
                        PointGlowPreMultiplied SoulParticle = new();
                        SoulParticle.Initialize(Main.rand.NextVector2FromRectangle(NPC.Hitbox), new Vector2(Main.rand.NextFloat(-1, 1), Main.rand.NextFloat(-1, 1)), ColorLib.Soul, 1f, 120);
                        ParticleEngine.Particles.Add(SoulParticle);
                    }
                }
            }
            else
            {
                SoundEngine.PlaySound(SoundID.Item154 with { PitchVariance = 0.5f }, NPC.Center);


                for (int i = 0; i < 4; i++)
                {
                    PointGlowPreMultiplied SoulParticle = new();
                    SoulParticle.Initialize(Main.rand.NextVector2FromRectangle(NPC.Hitbox), new Vector2(Main.rand.NextFloat(-1, 1), Main.rand.NextFloat(-1, 1)), ColorLib.Soul, 1f, 120);
                    ParticleEngine.Particles.Add(SoulParticle);
                }
            }
        }


        public override bool? CanBeHitByProjectile(Projectile projectile)
        {
            if (anyNodesAlive)
                return false;

            return base.CanBeHitByProjectile(projectile);
        }

        public List<int> ImmuneProjectiles = new List<int>()
        {
            ProjectileID.LastPrismLaser,
            ProjectileID.Meowmere,
            ProjectileID.SolarWhipSword,
            ProjectileID.SolarWhipSwordExplosion,
            ProjectileID.PhantasmArrow,
            ProjectileID.LunarFlare,
            ProjectileID.MoonlordArrow,
            ProjectileID.MoonlordArrowTrail,
            ProjectileID.VortexBeaterRocket,
            ProjectileID.StardustCellMinion,
            ProjectileID.StardustGuardian,
            ProjectileID.EmpressBlade,
            ProjectileID.NebulaArcanum,
            ProjectileID.NebulaArcanumExplosionShot,
            ProjectileID.NebulaArcanumExplosionShotShard,
            ProjectileID.NebulaArcanumSubshot,
            ProjectileID.NebulaBlaze1,
            ProjectileID.NebulaBlaze2,
        };


        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (anyNodesAlive)
            {
                NPC.immortal = true;
                modifiers.FinalDamage *= 0f;
            }
            if (ImmuneProjectiles.Contains(projectile.type))
            {
                modifiers.FinalDamage *= 0.5f;
            }
        }

        public override bool? CanBeHitByItem(Player player, Item item)
        {
            if (anyNodesAlive)
                return false;

            return base.CanBeHitByItem(player, item);
        }

        public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            if (anyNodesAlive)
            {
                NPC.immortal = true;
                modifiers.FinalDamage *= 0f;
            }
        }

        public bool ShouldHit = false;
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return ShouldHit;
        }

        public override bool? CanCollideWithPlayerMeleeAttack(Player player, Item item, Rectangle meleeAttackHitbox)
        {
            return base.CanCollideWithPlayerMeleeAttack(player, item, meleeAttackHitbox);
        }


        
        public override void AI()
        {
            AITimer++;
            //AITimer = 0;

            NPC.TargetClosest();

            if (Main.netMode != NetmodeID.MultiplayerClient && SpawnFlag == false)
            {
                if (bodySegmentHolder == 0)
                {
                    NPC.ai[2] = NPC.whoAmI;
                    NPC.realLife = NPC.whoAmI;

                    int Me = NPC.whoAmI;

                    //Normal spawn order

                    for (int i = 0; i < 60; i++)
                    {
                        int WyvBodyInt = ModContent.NPCType<WyvernCorpseBody1>();
                        if (i == 4 || i == 16 || i == 32 || i == 48)
                            WyvBodyInt = ModContent.NPCType<WyvernCorpseLegs>();
                        else if (i == 57)
                            WyvBodyInt = ModContent.NPCType<WyvernCorpseBody2>();
                        else if (i == 58)
                            WyvBodyInt = ModContent.NPCType<WyvernCorpseBody3>();
                        else if (i == 59)
                            WyvBodyInt = ModContent.NPCType<WyvernCorpseTail>();

                        int BodySegment = NPC.NewNPC(NPC.GetSource_FromAI(), (int)(NPC.position.X + NPC.width / 2), (int)(NPC.position.Y + NPC.height), WyvBodyInt, Me, 0, Me);



                        Main.npc[BodySegment].ai[2] = NPC.whoAmI;
                        Main.npc[BodySegment].realLife = NPC.whoAmI;
                        Main.npc[BodySegment].ai[1] = Me;
                        Main.npc[BodySegment].ai[3] = i + 1;

                        BodySegments.Add(Main.npc[BodySegment]);

                        // THIS is missing from your second implementation.
                        Main.npc[Me].ai[0] = BodySegment;

                        NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, BodySegment);

                        Me = BodySegment;
                    }


                    //Reverse spawn order

                    /*
                    for (int i = 60; i > 0; i--)
                    {
                        int WyvBodyInt = ModContent.NPCType<WyvernCorpseBody1>();
                        if (i == 4 || i == 16 || i == 32 || i == 48)
                            WyvBodyInt = ModContent.NPCType<WyvernCorpseLegs>();
                        else if (i == 2)
                            WyvBodyInt = ModContent.NPCType<WyvernCorpseBody2>();
                        else if (i == 1)
                            WyvBodyInt = ModContent.NPCType<WyvernCorpseBody3>();
                        else if (i == 0)
                            WyvBodyInt = ModContent.NPCType<WyvernCorpseTail>();

                        int BodySegment = NPC.NewNPC(NPC.GetSource_FromAI(), (int)(NPC.position.X + NPC.width / 2), (int)(NPC.position.Y + NPC.height), WyvBodyInt, Main.maxNPCs);



                        Main.npc[BodySegment].ai[2] = NPC.whoAmI;
                        Main.npc[BodySegment].realLife = NPC.whoAmI;
                        Main.npc[BodySegment].ai[1] = Me;
                        Main.npc[BodySegment].ai[3] = i - 1;

                        BodySegments.Add(Main.npc[BodySegment]);

                        // THIS is missing from your second implementation.
                        Main.npc[Me].ai[0] = BodySegment;

                        NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, BodySegment);

                        Me = BodySegment;
                    }
                    */


                    NPC.netUpdate = true;
                    SpawnFlag = true;
                }
            }

            NPC.dontTakeDamage = invulnerableFromNodes || invulnerableFromAttack;

        


            Vector2 ToPlayer = NPC.Center - player.Center;

            Vector2 ToPlayerInverse = player.Center - NPC.Center;

            if ((!TalidMod.EternityIsActive && !TalidMod.DeathIsActive))
            {
                if (Frame == 1 && !HasShedBlisters)
                {
                    for (int i = 0; i < BodySegments.Count(); i++)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), BodySegments[i].Center, Main.rand.NextVector2Circular(2, 2), ModContent.ProjectileType<IchorBlister>(), 50, 4, ai0: player.whoAmI);
                    }
                    HasShedBlisters = true;
                }
            }

            Vector2 RandNearPlayer = player.Center + new Vector2(Main.rand.NextFloat(-200f, 200f), Main.rand.NextFloat(-200f, 200f));

            ModifyHitDustAmounts();
            if (NPC.target < 0 || NPC.target == 250 || player.dead) NPC.TargetClosest(true);
            if (player.dead && NPC.timeLeft > 300) NPC.timeLeft = 300;

            iNodes = Main.npc.Where(n => n.active && n.type == ModContent.NPCType<IchorNode>()).ToList();

            foreach (NPC node in iNodes)
            {
                if (node != null && node.active)
                {
                    anyNodesAlive = true;
                }
            }



            nodeCount = iNodes.Count;

            if (nodeCount <= 0)
            {
                anyNodesAlive = false;
            }

            float radius = Opus.Sine(200f, 240f);

            if (anyNodesAlive)
            {
                Vector2[] NodePositions = Opus.GetEquidistantOrbitVectors(nodeCount, NPC.Center, 0.02f, radius);

                for (int i = 0; i < nodeCount; i++)
                {
                    Vector2 IdealVel = iNodes[i].Center - NodePositions[i];
                    float MSpeed = CurrentAttack == attackType.OrganCircle ? 200 : 48;
                    iNodes[i].SmoothMoveToPoint(NodePositions[i], MSpeed);
                }

                NPC.dontTakeDamage = true;
            }

            if (player.dead)
            {
                DeathInterval--;
                if (DeathInterval <= 0)
                {
                    NPC.active = false;
                }
            }

            CanDie = DeathTimer >= 301;

            if (!DTUtils.CalamityBossRushActive() && !FargoRushCompatibilitySystem.FargoRushActive)
            {
                if (TalidMod.EternityIsActive || TalidMod.DeathIsActive)
                {
                    if (NPC.life <= NPC.lifeMax * 0.01f)
                    {
                        DeathTimer++;
                        if (CanDie)
                        {
                            NPC.dontTakeDamage = false;
                            NPC.StrikeInstantKill();
                        }
                        else
                        {

                            AITimer = 0;
                            CurrentAttack = attackType.Follow;
                            NPC.aiStyle = -1;
                            NPC.dontTakeDamage = true;
                            NPC.life = (int)(NPC.lifeMax * 0.01f);

                            if (DeathTimer == 1)
                            {
                                StoredVolume = Main.musicVolume;
                                SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioFolder.Corpse + "/Death") { PauseBehavior = PauseBehavior.PauseWithGame, MaxInstances = 1 });

                                foreach (Projectile proj in Main.projectile)
                                {
                                    if (proj.active && DTUtils.OwnedByBossNPC[proj.type] == Type)
                                    {
                                        proj.active = false;
                                    }
                                }

                                if (player.HasBuff<SoulInferno>())
                                {
                                    player.ClearBuff(ModContent.BuffType<SoulInferno>());
                                }
                            }

                            NPC.velocity *= 0.97f;
                            FlashOpacity = MathHelper.Lerp(0f, 1f, DeathTimer / 300f);
                            Main.musicVolume = MathHelper.Lerp(StoredVolume, 0, DeathTimer / 300f);
                        }

                    }
                }
            }

            if (TalidMod.MasochistIsActive)
            {
                player.AddBuff(ModContent.BuffType<Passion>(), 60);
            }

            if ((TalidMod.EternityIsActive || TalidMod.DeathIsActive) && !DTUtils.CalamityBossRushActive())
            {
                Main.time = 12000;
                SunlightModification.Sunlight(0.01f, ColorLib.SoulLight, 2f);
            }

            NoDamageEffects();

            if (!TalidMod.MasochistIsActive)
            {
                if (NPC.life <= NPC.lifeMax * 0.75f)
                {
                    if (HasTriggeredNodes == false)
                    {
                        CurrentAttack = attackType.Nodes;

                        HasTriggeredNodes = true;

                    }
                }
            }



            if (ModContent.GetInstance<DTConfig>().EnableDebugMessages && Main.GameUpdateCount % 120 == 0)
            {
                Mod.Logger.Info($"Current State: {CurrentAttack}");
            }


            if (!TalidMod.EternityIsActive && !TalidMod.DeathIsActive)
            {
                Music = MusicLoader.GetMusicSlot(Mod, "Assets/Music/Tribulation");
                //Music = MusicLoader.GetMusicSlot(Mod, "Assets/Music/UnfinishedBoss");
            }
            if ((TalidMod.EternityIsActive || TalidMod.DeathIsActive) && !TalidMod.MasochistIsActive)
            {
                Music = MusicLoader.GetMusicSlot(Mod, "Assets/Music/WyvEtern");
            }
            if (TalidMod.MasochistIsActive)
            {
                Music = MusicLoader.GetMusicSlot(Mod, "Assets/Music/MasoWyvern");
            }

            ManageShakeTimers();

            ImportantMathematics();


            switch (CurrentAttack)
            {
                case attackType.Follow:
                    {
                        NumBombs = 0;
                        PostCrystalWaitTime = 0;
                        HasSpawnedOrb = false;

                        if (AITimer >= IdleTime)
                        {
                            CurrentAttack = attackType.BloodBombs;
                        }
                        break;
                    }

                case attackType.BloodBombs:
                    {
                        if (!TalidMod.EternityIsActive && !TalidMod.DeathIsActive)
                        {
                            AI_BloodBombs();
                        }
                        else
                        {
                            if (AITimer == 241)
                            {
                                SoundEngine.PlaySound(Roar);
                                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(500, 100), Vector2.Zero, ModContent.ProjectileType<SoulFountain>(), 200, 4);
                                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(-500, 100), Vector2.Zero, ModContent.ProjectileType<SoulFountain>(), 200, 4);
                            }

                            if (AITimer > 540)
                            {
                                EternityHeadBeamWarningOpacity += 0.01f;
                            }
                        }

                        if (AITimer >= BombTime)
                        {
                            CurrentAttack = attackType.Organs;
                        }
                        break;
                    }
                case attackType.Organs:
                    {

                        if (!TalidMod.EternityIsActive && !TalidMod.DeathIsActive)
                        {
                            if (AI_Organs())
                            {
                                CurrentAttack = attackType.CrystalBombMatrix;
                            }
                        }
                        else
                        {
                            if (AITimer == BombTime + 1)
                            {
                                EternityHeadBeamWarningOpacity = 0f;
                                SoundEngine.PlaySound(Kill);
                                SoundEngine.PlaySound(DTAssetLib.Impacts.KCrystalConsume);
                                SoundEngine.PlaySound(SoundID.Zombie104);
                                EternityHeadBeams = Opus.RadialSpreadProjectile(ModContent.ProjectileType<SoulBeam2>(), 2, NPC.Center, 60, 4, 0.0001f, ai1: NPC.rotation, offset: NPC.rotation);
                            }

                            if (EternityHeadBeams != null)
                            {
                                if (EternityHeadBeams[0] != null)
                                {
                                    EternityHeadBeams[0].rotation = NPC.rotation;
                                    EternityHeadBeams[0].Center = NPC.Center;
                                }
                                if (EternityHeadBeams[1] != null)
                                {
                                    EternityHeadBeams[1].rotation = NPC.rotation + MathHelper.Pi;
                                    EternityHeadBeams[1].Center = NPC.Center;
                                }
                            }
                            if (AITimer >= OrganTime)
                            {
                                CurrentAttack = attackType.CrystalBombMatrix;
                                EternityHeadBeams[0] = null;
                                EternityHeadBeams[1] = null;
                            }
                        }
                        break;
                    }
                case attackType.CrystalBombMatrix:
                    {
                        if (!TalidMod.EternityIsActive && !TalidMod.DeathIsActive)
                        {
                            AI_CrystalBombMatrix();

                            Vector2 Above = player.Center + new Vector2(0, -400);

                            NPC.SmoothMoveToPoint(Above, 40f);

                            NPC.dontTakeDamage = true;
                            ShouldHit = false;

                            for (int i = 0; i < iNodes.Count; i++)
                            {
                                iNodes[i].dontTakeDamage = true;
                            }

                            if (NumBombs >= 5)
                            {
                                if (PostCrystalWaitTime < 120)
                                {
                                    PostCrystalWaitTime++;
                                }
                                else
                                {
                                    CurrentAttack = attackType.ChargeLaserOrb;
                                    NPC.dontTakeDamage = false;
                                    ShouldHit = true;
                                    for (int i = 0; i < iNodes.Count; i++)
                                    {
                                        iNodes[i].dontTakeDamage = false;
                                    }
                                    NPC.damage = 70;
                                }
                            }
                        }
                        else
                        {
                            Vector2 Above = player.Center + new Vector2(0, -400);

                            NPC.SmoothMoveToPoint(Above, 40f);

                            NPC.dontTakeDamage = true;
                            ShouldHit = false;

                            for (int i = 0; i < iNodes.Count; i++)
                            {
                                iNodes[i].dontTakeDamage = true;
                            }

                            if (AITimer == OrganTime + 1)
                            {
                                StoredCenter = player.Center;
                                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center, Vector2.Zero, ModContent.ProjectileType<BindingRing>(), 0, 0, ai0: player.whoAmI, ai1: 400);
                            }

                            if (AITimer == OrganTime + 10)
                            {
                                Opus.RingSpreadProjectile(ModContent.ProjectileType<SoulNeedle>(), TalidMod.MasochistIsActive ? 6 : 3, StoredCenter, 410, 30, 3, 7, offset: Main.rand.NextFloat(MathHelper.TwoPi));
                            }
                            if (AITimer == OrganTime + 70)
                            {
                                Opus.RingSpreadProjectile(ModContent.ProjectileType<SoulNeedle>(), TalidMod.MasochistIsActive ? 8 : 4, StoredCenter, 410, 30, 3, 7, offset: Main.rand.NextFloat(MathHelper.TwoPi));
                            }
                            if (AITimer == OrganTime + 130)
                            {
                                Opus.RingSpreadProjectile(ModContent.ProjectileType<SoulNeedle>(), TalidMod.MasochistIsActive ? 10 : 5, StoredCenter, 410, 30, 3, 7, offset: Main.rand.NextFloat(MathHelper.TwoPi));
                            }

                            if (AITimer < OrganTime + 800 && AITimer > OrganTime + 200)
                            {
                                NeedleOffset += 0.01f;

                                if (AITimer % 10 == 0)
                                {
                                    if (!TalidMod.MasochistIsActive)
                                    {
                                        Vector2 Outer = StoredCenter + new Vector2(410, 0).RotatedBy(NeedleOffset);
                                        Projectile.NewProjectile(NPC.GetSource_FromAI(), Outer, Outer.DirectionFrom(StoredCenter) * 7f, ModContent.ProjectileType<SoulNeedle>(), 30, 2);
                                    }
                                    else
                                    {

                                        Vector2 Outer = StoredCenter + new Vector2(410, 0).RotatedBy(NeedleOffset);
                                        Projectile.NewProjectile(NPC.GetSource_FromAI(), Outer, Outer.DirectionFrom(StoredCenter) * 7f, ModContent.ProjectileType<SoulNeedle>(), 30, 2);

                                        Vector2 Outer2 = StoredCenter + new Vector2(410, 0).RotatedBy(NeedleOffset + MathHelper.PiOver2);
                                        Projectile.NewProjectile(NPC.GetSource_FromAI(), Outer2, Outer2.DirectionFrom(StoredCenter) * 7f, ModContent.ProjectileType<SoulNeedle>(), 30, 2);


                                    }
                                }
                            }


                            if (AITimer < OrganTime + 1600 && AITimer > OrganTime + 800)
                            {
                                if (!TalidMod.MasochistIsActive)
                                {
                                    NeedleOffset += 0.01f;
                                }
                                else
                                {
                                    NeedleOffset -= 0.01f;
                                }

                                if (AITimer % 10 == 0)
                                {
                                    if (!TalidMod.MasochistIsActive)
                                    {
                                        Vector2 Outer = StoredCenter + new Vector2(410, 0).RotatedBy(NeedleOffset);
                                        Projectile.NewProjectile(NPC.GetSource_FromAI(), Outer, Outer.DirectionFrom(StoredCenter) * 7f, ModContent.ProjectileType<SoulNeedle>(), 30, 2);

                                        Vector2 Outer2 = StoredCenter + new Vector2(410, 0).RotatedBy(NeedleOffset + MathHelper.PiOver2);
                                        Projectile.NewProjectile(NPC.GetSource_FromAI(), Outer2, Outer2.DirectionFrom(StoredCenter) * 7f, ModContent.ProjectileType<SoulNeedle>(), 30, 2);
                                    }
                                    else
                                    {

                                        Vector2 Outer = StoredCenter + new Vector2(410, 0).RotatedBy(NeedleOffset);
                                        Projectile.NewProjectile(NPC.GetSource_FromAI(), Outer, Outer.DirectionFrom(StoredCenter) * 7f, ModContent.ProjectileType<SoulNeedle>(), 30, 2);

                                        Vector2 Outer2 = StoredCenter + new Vector2(410, 0).RotatedBy(NeedleOffset + (MathHelper.Pi / 3));
                                        Projectile.NewProjectile(NPC.GetSource_FromAI(), Outer2, Outer2.DirectionFrom(StoredCenter) * 7f, ModContent.ProjectileType<SoulNeedle>(), 30, 2);

                                        Vector2 Outer3 = StoredCenter + new Vector2(410, 0).RotatedBy(NeedleOffset + ((MathHelper.Pi / 3) * 2));
                                        Projectile.NewProjectile(NPC.GetSource_FromAI(), Outer3, Outer3.DirectionFrom(StoredCenter) * 7f, ModContent.ProjectileType<SoulNeedle>(), 30, 2);
                                    }
                                }

                                if (NPC.life > NPC.lifeMax * 0.2f)
                                {
                                    for (int i = 0; i < 4; i++)
                                    {
                                        PixelParticle pixel = new();
                                        pixel.Initialize(StoredCenter, new Vector2(10, 0).RotatedBy((MathHelper.PiOver4 + (MathHelper.PiOver2 * i)) + Main.rand.NextFloat(-0.05f, 0.05f)), ColorLib.Soul, 2f);
                                        ParticleEngine.BehindProjectiles.Add(pixel);
                                    }
                                }
                                else
                                {
                                    for (int i = 0; i < 6; i++)
                                    {
                                        PixelParticle pixel = new();
                                        pixel.Initialize(StoredCenter, new Vector2(10, 0).RotatedBy(((MathHelper.Pi / 3) * i) + Main.rand.NextFloat(-0.05f, 0.05f)), ColorLib.Soul, 2f);
                                        ParticleEngine.BehindProjectiles.Add(pixel);
                                    }
                                }

                            }


                            if (AITimer == OrganTime + 1660)
                            {
                                SoundEngine.PlaySound(DTAssetLib.ScholarShieldSounds.Break);
                                if (NPC.life > NPC.lifeMax * 0.2f)
                                {
                                    Opus.RadialSpreadProjectile(ModContent.ProjectileType<SoulBeam>(), 4, StoredCenter, 30, 3, 0.00001f, offset: MathHelper.PiOver4);
                                }
                                else
                                {
                                    Opus.RadialSpreadProjectile(ModContent.ProjectileType<SoulBeam>(), 6, StoredCenter, 30, 3, 0.00001f, offset: 0);
                                }
                            }


                            if (AITimer > MatrixTime)
                            {
                                CurrentAttack = attackType.MagicTeeth;
                            }
                        }
                    }
                    break;
                case attackType.ChargeLaserOrb:
                    {
                        bool Active = Main.npc.Any(n => n.active && n.type == ModContent.NPCType<SoulOrb>());

                        if (Active)
                        {

                        }
                        else
                        {
                            if (!HasSpawnedOrb)
                            {
                                SoundEngine.PlaySound(Kill);
                                NPC.NewNPCDirect(NPC.GetSource_FromAI(), NPC.Center, ModContent.NPCType<SoulOrb>(), ai0: player.whoAmI);
                                HasSpawnedOrb = true;
                            }
                            else
                            {
                                CurrentAttack = attackType.MagicTeeth;
                            }
                        }
                    }
                    break;
                case attackType.MagicTeeth:
                    {
                        if (!TalidMod.EternityIsActive && !TalidMod.DeathIsActive)
                        {
                            AI_ToothRounds();

                            if (ToothRoundCount >= 4)
                            {
                                CurrentAttack = attackType.OrganCircle;
                                ToothRoundCount = 0;

                            }
                        }
                        else
                        {
                            if (AITimer < MatrixTime + 180)
                            {
                                NPC.velocity *= 0.9f;
                            }
                            if (AITimer == MatrixTime + 180)
                            {
                                SoundEngine.PlaySound(Roar);
                                for (int i = 0; i < 25; i++)
                                {
                                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.Center.DirectionTo(player.Center).RotatedByRandom(MathHelper.PiOver2) * Main.rand.NextFloat(7f, 20f), ModContent.ProjectileType<SoulSpit>(), 60, 4);
                                }
                                for (int i = 0; i < 7; i++)
                                {
                                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.Center.DirectionTo(player.Center).RotatedByRandom(MathHelper.PiOver2) * Main.rand.NextFloat(7f, 20f), ModContent.ProjectileType<StunBomb>(), 60, 4);
                                }
                            }

                            if (AITimer >= MatrixTime + 240)
                            {
                                CurrentAttack = attackType.OrganCircle;
                            }

                        }
                        break;
                    }
                case attackType.OrganCircle:
                    {
                        OrganSpinRotOff += 0.1f;

                        if (!OrganSpinRecordPlayer)
                        {
                            OrganSpinCenter = player.MountedCenter;
                            OrganSpinRecordPlayer = true;
                        }
                        else
                        {
                            if (!TalidMod.EternityIsActive && !TalidMod.DeathIsActive)
                            {
                                if (OrganSpinSpawnCount < 20)
                                {
                                    player.wingTime = player.wingTimeMax;

                                    float orbitradius = anyNodesAlive ? 1700 : 1000;
                                    Vector2 targetPoint = OrganSpinCenter + new Vector2(orbitradius, 0).RotatedBy(OrganSpinRotOff);

                                    NPC.SmoothMoveToPoint(targetPoint, 160, 200);

                                    if (player.Distance(OrganSpinCenter) > 990)
                                    {
                                        player.Center = OrganSpinCenter + new Vector2(950, 0).RotatedBy(OrganSpinCenter.DirectionTo(player.Center).ToRotation());
                                    }

                                    if (AITimer % 120 == 0)
                                    {
                                        SoundEngine.PlaySound(Attack);
                                        for (int i = 0; i < 2; i++)
                                        {
                                            Vector2 sp = BodySegments[Main.rand.Next(BodySegments.Count)].Center;
                                            Projectile.NewProjectile(NPC.GetSource_FromAI(), sp, sp.DirectionTo(OrganSpinCenter) * 8f, ModContent.ProjectileType<OrganProjectile>(), 50, 6, ai0: player.whoAmI);
                                        }
                                        OrganSpinSpawnCount++;
                                    }
                                }

                                else
                                {
                                    CurrentAttack = attackType.Follow;
                                    NPC.velocity *= 0.05f;
                                    OrganSpinRecordPlayer = false;
                                    OrganSpinSpawnCount = 0;
                                    AITimer = 0;
                                }
                            }
                            else
                            {
                                player.wingTime = player.wingTimeMax;

                                float orbitradius = anyNodesAlive ? 1700 : 1000;
                                Vector2 targetPoint = OrganSpinCenter + new Vector2(orbitradius, 0).RotatedBy(OrganSpinRotOff);

                                NPC.SmoothMoveToPoint(targetPoint, 160, 200);

                                float velocity = (NPC.life > NPC.lifeMax * 0.2f) ? 12f : 21f;

                                if (AITimer == MatrixTime + 300)
                                {
                                    if (TalidMod.MasochistIsActive)
                                    {
                                        Projectile Ring = Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), OrganSpinCenter, Vector2.Zero, ModContent.ProjectileType<BindingRing>(), 0, 0, ai0: player.whoAmI, ai1: 900);
                                        Ring.timeLeft = 600;
                                        Projectile Radiance1 = Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), Ring.Center, Main.rand.NextVector2CircularEdge(velocity, velocity), ModContent.ProjectileType<DivineRadiance>(), 40, 2);
                                        Projectile Radiance2 = Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), Ring.Center, Main.rand.NextVector2CircularEdge(velocity, velocity), ModContent.ProjectileType<DivineRadiance>(), 40, 2);
                                        if (Radiance1.ModProjectile is DivineRadiance radiance1 && Radiance2.ModProjectile is DivineRadiance radiance2 && Ring.ModProjectile is BindingRing ring)
                                        {
                                            radiance1.Parent = ring;
                                            radiance2.Parent = ring;
                                        }
                                    }
                                    else
                                    {
                                        Projectile Ring = Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), OrganSpinCenter, Vector2.Zero, ModContent.ProjectileType<BindingRing>(), 0, 0, ai0: player.whoAmI, ai1: 900);
                                        Ring.timeLeft = 600;
                                        Projectile Radiance = Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), Ring.Center, Main.rand.NextVector2CircularEdge(12f, 12f), ModContent.ProjectileType<DivineRadiance>(), 40, 2);
                                        if (Radiance.ModProjectile is DivineRadiance radiance && Ring.ModProjectile is BindingRing ring)
                                        {
                                            radiance.Parent = ring;
                                        }
                                    }

                                }

                                if (AITimer == MatrixTime + 1020)
                                {
                                    CurrentAttack = attackType.Follow;
                                    NPC.velocity *= 0.05f;
                                    OrganSpinRecordPlayer = false;
                                    OrganSpinSpawnCount = 0;
                                    AITimer = 0;
                                }
                            }
                        }
                        break;
                    }
                case attackType.Nodes:

                    NPC.aiStyle = -1;
                    NodeSpawn();

                    CurrentAttack = attackType.Follow;

                    break;
                case attackType.Enraged:
                    {
                        NPC.dontTakeDamage = true;
                        NPC.damage = 300;
                        break;
                    }
            }



            NPC.rotation = (float)Math.Atan2(NPC.velocity.Y, NPC.velocity.X) + 1.57f;

        }

        void ManageShakeTimers()
        {
            // Ensure per-node shake arrays are sized to the current node count and preserve previous values
            if (nodeCount > 0)
            {
                if (NodeShakeTimers == null || NodeShakeTimers.Length != nodeCount)
                {
                    int oldLen = NodeShakeTimers?.Length ?? 0;
                    int[] newTimers = new int[nodeCount];
                    float[] newMaxX = new float[nodeCount];
                    float[] newMaxY = new float[nodeCount];
                    if (oldLen > 0)
                    {
                        int copy = Math.Min(oldLen, nodeCount);
                        Array.Copy(NodeShakeTimers, newTimers, copy);
                        if (NodeShakeMaxX != null) Array.Copy(NodeShakeMaxX, newMaxX, Math.Min(NodeShakeMaxX.Length, copy));
                        if (NodeShakeMaxY != null) Array.Copy(NodeShakeMaxY, newMaxY, Math.Min(NodeShakeMaxY.Length, copy));
                    }
                    NodeShakeTimers = newTimers;
                    NodeShakeMaxX = newMaxX;
                    NodeShakeMaxY = newMaxY;
                }

                // Ensure UI array exists
                if (WyvernCorpseHealthBar.NodeLockShake == null || WyvernCorpseHealthBar.NodeLockShake.Length != nodeCount)
                {
                    WyvernCorpseHealthBar.NodeLockShake = new Vector2[nodeCount];
                }

                // Update each node's timer and max offsets, then drive the UI shake positions
                for (int i = 0; i < nodeCount; i++)
                {
                    if (NodeShakeTimers[i] < 120)
                        NodeShakeTimers[i]++;

                    NodeShakeMaxX[i] = MathHelper.Lerp(10f, 0f, NodeShakeTimers[i] / 120f);
                    NodeShakeMaxY[i] = NodeShakeMaxX[i];

                    if (iNodes[i].active && iNodes[i].life > 0)
                    {
                        // random offset in both directions
                        WyvernCorpseHealthBar.NodeLockShake[i] = new Vector2(
                            Main.rand.NextFloat(-NodeShakeMaxX[i], NodeShakeMaxX[i]),
                            Main.rand.NextFloat(-NodeShakeMaxY[i], NodeShakeMaxY[i])
                        );
                    }
                    else
                    {
                        WyvernCorpseHealthBar.NodeLockShake[i] = Vector2.Zero;
                    }
                }
            }
        }





        public void ImportantMathematics()
        {
            Player player = Main.player[NPC.target];
            int num107 = (int)(NPC.position.X / 16f) - 1;
            int num108 = (int)((NPC.position.X + NPC.width) / 16f) + 2;
            int num109 = (int)(NPC.position.Y / 16f) - 1;
            int num110 = (int)((NPC.position.Y + NPC.height) / 16f) + 2;

            if (num107 < 0) num107 = 0;
            if (num108 > Main.maxTilesX) num108 = Main.maxTilesX;
            if (num109 < 0) num109 = 0;
            if (num110 > Main.maxTilesY) num110 = Main.maxTilesY;
            if (NPC.velocity.X < 0f) NPC.spriteDirection = 1;
            if (NPC.velocity.X > 0f) NPC.spriteDirection = -1;

            float num115 = 16f;
            float num116 = 0.4f;

            Vector2 vector14 = new Vector2(NPC.position.X + NPC.width * 0.5f, NPC.position.Y + NPC.height * 0.5f);
            float num118 = Main.rand.Next(-500, 501) + player.position.X + (player.width / 2);
            float num119 = Main.rand.Next(-500, 501) + player.position.Y + (player.height / 2);
            num118 = ((int)(num118 / 16f) * 16);
            num119 = ((int)(num119 / 16f) * 16);
            vector14.X = ((int)(vector14.X / 16f) * 16);
            vector14.Y = ((int)(vector14.Y / 16f) * 16);
            num118 -= vector14.X;
            num119 -= vector14.Y;
            float num120 = (float)Math.Sqrt((num118 * num118 + num119 * num119));

            float num123 = Math.Abs(num118);
            float num124 = Math.Abs(num119);
            float num125 = num115 / num120;
            num118 *= num125;
            num119 *= num125;

            bool flag14 = false;
            if (((NPC.velocity.X > 0f && num118 < 0f) || (NPC.velocity.X < 0f && num118 > 0f) || (NPC.velocity.Y > 0f && num119 < 0f) || (NPC.velocity.Y < 0f && num119 > 0f)) && Math.Abs(NPC.velocity.X) + Math.Abs(NPC.velocity.Y) > num116 / 2f && num120 < 300f)
            {
                flag14 = true;
                if (Math.Abs(NPC.velocity.X) + Math.Abs(NPC.velocity.Y) < num115) NPC.velocity *= 1.1f;
            }
            if (NPC.position.Y > player.position.Y || (player.position.Y / 16f) > Main.worldSurface || player.dead)
            {
                flag14 = true;
                if (Math.Abs(NPC.velocity.X) < num115 / 2f)
                {
                    if (NPC.velocity.X == 0f) NPC.velocity.X = NPC.velocity.X - NPC.direction;
                    NPC.velocity.X = NPC.velocity.X * 1.1f;
                }
                else
                {
                    if (NPC.velocity.Y > -num115) NPC.velocity.Y = NPC.velocity.Y - num116;
                }
            }
            if (!flag14)
            {
                if ((NPC.velocity.X > 0f && num118 > 0f) || (NPC.velocity.X < 0f && num118 < 0f) || (NPC.velocity.Y > 0f && num119 > 0f) || (NPC.velocity.Y < 0f && num119 < 0f))
                {
                    if (NPC.velocity.X < num118) NPC.velocity.X = NPC.velocity.X + num116;
                    else
                    {
                        if (NPC.velocity.X > num118) NPC.velocity.X = NPC.velocity.X - num116;
                    }
                    if (NPC.velocity.Y < num119) NPC.velocity.Y = NPC.velocity.Y + num116;
                    else
                    {
                        if (NPC.velocity.Y > num119) NPC.velocity.Y = NPC.velocity.Y - num116;
                    }
                    if (Math.Abs(num119) < num115 * 0.2 && ((NPC.velocity.X > 0f && num118 < 0f) || (NPC.velocity.X < 0f && num118 > 0f)))
                    {
                        if (NPC.velocity.Y > 0f) NPC.velocity.Y = NPC.velocity.Y + num116 * 2f;
                        else NPC.velocity.Y = NPC.velocity.Y - num116 * 2f;
                    }
                    if (Math.Abs(num118) < num115 * 0.2 && ((NPC.velocity.Y > 0f && num119 < 0f) || (NPC.velocity.Y < 0f && num119 > 0f)))
                    {
                        if (NPC.velocity.X > 0f) NPC.velocity.X = NPC.velocity.X + num116 * 2f;
                        else NPC.velocity.X = NPC.velocity.X - num116 * 2f;
                    }
                }
                else
                {
                    if (num123 > num124)
                    {
                        if (NPC.velocity.X < num118) NPC.velocity.X = NPC.velocity.X + num116 * 1.1f;
                        else
                        {
                            if (NPC.velocity.X > num118) NPC.velocity.X = NPC.velocity.X - num116 * 1.1f;
                        }
                        if ((Math.Abs(NPC.velocity.X) + Math.Abs(NPC.velocity.Y)) < num115 * 0.5)
                        {
                            if (NPC.velocity.Y > 0f) NPC.velocity.Y = NPC.velocity.Y + num116;
                            else NPC.velocity.Y = NPC.velocity.Y - num116;
                        }
                    }
                    else
                    {
                        if (NPC.velocity.Y < num119) NPC.velocity.Y = NPC.velocity.Y + num116 * 1.1f;
                        else
                        {
                            if (NPC.velocity.Y > num119) NPC.velocity.Y = NPC.velocity.Y - num116 * 1.1f;
                        }
                        if ((Math.Abs(NPC.velocity.X) + Math.Abs(NPC.velocity.Y)) < num115 * 0.5)
                        {
                            if (NPC.velocity.X > 0f) NPC.velocity.X = NPC.velocity.X + num116;
                            else NPC.velocity.X = NPC.velocity.X - num116;
                        }
                    }
                }
            }
        }

        public static void DrawHealingShadow(NPC npc, Vector2 Center, Vector2 offset, Color color, float rotationOffset = 0f)
        {
            Texture2D value = TextureAssets.Npc[npc.type].Value;
            Vector2 origin = value.Size() / 2f;
            SpriteEffects effects = SpriteEffects.None;
            if (npc.spriteDirection == 1)
            {
                effects = SpriteEffects.FlipHorizontally;
            }
            Main.EntitySpriteDraw(value, Center + offset.RotatedBy(rotationOffset) - Main.screenPosition, new Rectangle?(npc.frame), color * 0.5f, npc.rotation, value.Size() / 2f, npc.scale, effects);
        }


        public void AI_BloodBombs()
        {
            int Damage = (int)MathHelper.Lerp(5, 100, LifeProgress);
            int Interval = (int)MathHelper.Lerp(12, 4, LifeProgress);
            if (AITimer % Interval == 0)
            {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Main.rand.NextVector2Circular(10, 10), ModContent.ProjectileType<FleshBomb>(), Damage, 4);
            }
        }

      
        public bool AI_Organs()
        {
            int damage = (int)MathHelper.Lerp(5, 100, LifeProgress);
            Player player = Main.player[NPC.target];

            Vector2 toPlayer = player.Center - BodySegments[organSegmentIndex].Center;
            toPlayer.Normalize();

            if (AITimer % 6 == 0)
            {
                if (organSegmentIndex >= BodySegments.Count - 1)
                {
                    organSegmentIndex = 0;
                    return true;
                }

                SoundEngine.PlaySound(Attack);



                Projectile organ = Projectile.NewProjectileDirect(
                    NPC.GetSource_FromAI(),
                    BodySegments[organSegmentIndex].Center,
                    toPlayer * 6,
                    ModContent.ProjectileType<OrganProjectile>(),
                    damage,
                    4,
                    ai0: player.whoAmI);

                organSegmentIndex++;
            }

            return false;
        }


        public void AI_CrystalBombMatrix()
        {
            int Damage = (int)MathHelper.Lerp(5, 100, LifeProgress);
            int Interval = DTUtils.CalamityBossRushActive() ? 240 : (int)MathHelper.Lerp(600, 240, LifeProgress);

            Vector2[] Positions = Opus.GetEquidistantVectors(4, player.Center, 700, MathHelper.PiOver4);

            int type = ModContent.ProjectileType<CrystalBomb>();
            if (Frame == 4 || Frame == 5)
            {
                type = ModContent.ProjectileType<SoulCrystalBomb>();
            }

            if (AITimer % Interval == 0)
            {
                SoundEngine.PlaySound(Attack);
                for (int i = 0; i < Positions.Length; i++)
                {
                    Projectile B = Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), Positions[i], Vector2.Zero, type, Damage, 0);
                    B.timeLeft = 180;
                }

                if (Main.masterMode)
                {
                    for (int i = 0; i < Positions.Length; i++)
                    {
                        Projectile B2 = Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), Positions[i], Main.rand.NextVector2Circular(3, 3), ModContent.ProjectileType<IchorBlister>(), (int)(Damage * 0.75f), 0);
                        B2.timeLeft = 180;
                    }
                }
                NumBombs++;
            }
        }

        public void AI_ToothRounds()
        {
            Vector2[] P = Opus.GetEquidistantVectors(6, Main.player[NPC.target].Center, 300, Main.rand.NextFloat(MathHelper.TwoPi));
            if (ToothRoundCount < 4 && AITimer % 240 == 0)
            {
                SoundEngine.PlaySound(Roar);
                for (int i = 0; i < P.Length; i++)
                {
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.Center.DirectionTo(P[i]) * 20f, ModContent.ProjectileType<PossessedTooth>(), 50, 6);
                }
                ToothRoundCount++;
            }
        }


        public void NodeSpawn()
        {
            float radius = 200;
            int projectileCount = 3;


            SoundEngine.PlaySound(NodeSpawnSound);

            for (int i = 0; i < projectileCount; i++)
            {
                // Get evenly spaced angle with rotation offset
                float angle = MathHelper.TwoPi * i / projectileCount;
                Vector2 spawnOffset = radius * angle.ToRotationVector2(); // position on the circle
                Vector2 spawnPosition = NPC.Center + spawnOffset;

                NPC.NewNPC(Entity.GetSource_FromThis(), (int)spawnPosition.X, (int)spawnPosition.Y, ModContent.NPCType<IchorNode>());

            }
        }



        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {


            // Do NOT misuse the ModifyNPCLoot and OnKill hooks: the former is only used for registering drops, the latter for everything else

            // The order in which you add loot will appear as such in the Bestiary. To mirror vanilla boss order:
            // 1. Trophy
            // 2. Classic Mode ("not expert")
            // 3. Expert Mode (usually just the treasure bag)
            // 4. Master Mode (relic first, pet last, everything else in between)



            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Item_WyvernCorpseTrophy>(), 10));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PhantasmalRemnant>(), 1, 10, 22));
            npcLoot.Add(ItemDropRule.Common(ItemID.SoulofFlight, 1, 5, 20));



            LeadingConditionRule notExpertRule = new LeadingConditionRule(new Conditions.NotExpert());

            notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<RibChainsaw>(), 2, 1, 1));
            notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<WyvernTail>(), 2, 1, 1));
            notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<GreatFlayer>(), 2, 1, 1));
            notExpertRule.OnSuccess(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<WyvernSkull>(), 5, 1, 1));

            if (DTCrossMod.RemnantsIsLoaded)
            {
                notExpertRule.OnFailedConditions(ItemDropRule.Common(ModContent.ItemType<WyvernCorpseArtifact>()));
            }

            npcLoot.Add(notExpertRule);

            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<WyvernCorpseLootBag>()));


            npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<DivineVessel>()));
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<Item_WyvernCorpseRelic>()));
            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<Item_WyvernCorpseMemoryPedistal>()));


            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<HaepienNodeCharm>(), 20, 1, 1));


        }

        public override void OnKill()
        {
            SunlightModification.Reset();
            //SoundEngine.StopTrackedSounds();
            ModContent.GetInstance<WyvernCorpseMasochistMusicVolumeRestorationSystem>().ShouldFadeBackMusic = true;
            if (TalidMod.MasochistIsActive && !DTConfig.instance.PhotosensitivityMode)
            {
                ScreenFlashSystem.FlashIntensity = 1f;
                
            }

            SoulSky.DrawSky = false;
        }

    



    }

    public class WyvernCorpseMasochistMusicVolumeRestorationSystem : ModSystem
    {
        public bool ShouldFadeBackMusic = false;
        float storedVolume = 1f;

        public int Wait = 0;
        public override void PostUpdateNPCs()
        {
            WyvernCorpseHead head = Main.npc.Where(n => n.active && n.type == ModContent.NPCType<WyvernCorpseHead>()).Select(n => n.ModNPC as WyvernCorpseHead).FirstOrDefault();


            if (head != null)
            {
                storedVolume = head.StoredVolume;

            }

            if (ShouldFadeBackMusic)
            {
                if (Wait < 300)
                {
                    Wait++;
                }
                else
                {
                    if (Main.musicVolume < storedVolume)
                    {
                        Main.musicVolume += 0.001f;
                    }
                }
            }
            else
            {
                Wait = 0;
            }
        }
    }

    [AutoloadHead]
    public class IchorNode : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.CanHitPastShimmer[Type] = true;
            NPCID.Sets.DontDoHardmodeScaling[Type] = true;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;
            NPCID.Sets.TrailCacheLength[Type] = 20;
            NPCID.Sets.TrailingMode[Type] = 3;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Hide = true
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, value);
        }

        public override void SetDefaults()
        {
            NPC.width = 64;
            NPC.height = 100;
            NPC.aiStyle = -1;
            NPC.damage = 25;
            NPC.defense = 50;
            NPC.lifeMax = 20000;
            if (DTUtils.CalamityBossRushActive() || FargoRushCompatibilitySystem.FargoRushActive)
            {
                NPC.lifeMax = 900000;
                NPC.defense = 60;
            }

            NPC.HitSound = new SoundStyle("Talid/Assets/Audio/NodeHit");
            NPC.DeathSound = new SoundStyle("Talid/Assets/Audio/NodeExplode");
            NPC.noGravity = true;
            NPC.lavaImmune = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.timeLeft = 150000;
            //NPC.boss = true;
            NPC.npcSlots = 12f;
            NPC.netID = ModContent.NPCType<IchorNode>();
        }

        public void NoDamageEffects()
        {
            if (NPC.dontTakeDamage)
            {
                //Fade out
                if (NPC.Opacity > 0)
                {
                    NPC.Opacity -= 0.05f;
                }

            }
            else
            {
                //Fade in
                if (NPC.Opacity < 1)
                {
                    NPC.Opacity += 0.05f;
                }
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D Tex = TextureAssets.Npc[Type].Value;
            Texture2D GlowTex = ModContent.Request<Texture2D>(Texture + "_Glow").Value;
            Texture2D Trail = ModContent.Request<Texture2D>(DTAssetLib.ExtrasPath + "/IchorNodeMask").Value;

            for (int i = NPC.oldPos.Length - 1; i > 0; i--)
            {
                float progress = (float)i / NPC.oldPos.Length;

                float Mult = MathHelper.Lerp(1f, 0f, progress);

                Color TrailColor = OpusColorUtils.MultiLerp(progress, ColorLib.IchorCrystalColorMap);

                Main.EntitySpriteDraw(Trail, NPC.OldCenter()[i] - screenPos, null, TrailColor * Mult * NPC.Opacity, NPC.oldRot[i], Trail.Size() / 2, NPC.scale, SpriteEffects.None);
            }




            Main.EntitySpriteDraw(Tex, NPC.Center - screenPos, null, drawColor * NPC.Opacity, NPC.rotation, Tex.Size() / 2, NPC.scale, SpriteEffects.None);
            Main.EntitySpriteDraw(GlowTex, NPC.Center - screenPos, null, Color.White * NPC.Opacity, NPC.rotation, GlowTex.Size() / 2, NPC.scale, SpriteEffects.None);
            return false;
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => new bool?(false);

        public override void SetBestiary(Terraria.GameContent.Bestiary.BestiaryDatabase database, Terraria.GameContent.Bestiary.BestiaryEntry bestiaryEntry)
        {

        }
        public override bool CheckActive()
        {
            return false;
        }

        public enum AIState
        {
            Idle,
            Slam,
            CrystalX,
            Pikes
        }

        public AIState currentState;
        public List<NPC> allNodes = new List<NPC>();
        public bool InPositionToSlam = false;
        public bool HasSlammed = false;
        public int ScreenIntervals;
        public int AwakenTimer = 1200;
        public Vector2 OrbitCenter;
        public override void AI()
        {
            NPC.TargetClosest();
            Player player = Main.player[NPC.target];

            NoDamageEffects();

            // Find the boss once per tick
            NPC bossNPC = Main.npc.FirstOrDefault(n => n.active && n.type == ModContent.NPCType<WyvernCorpseHead>());



            if (bossNPC == null)
            {
                NPC.active = false; // despawn if parent is gone
                return;
            }

            if (bossNPC.ModNPC is WyvernCorpseHead head)
            {
                if (head.invulnerableFromAttack)
                {
                    NPC.dontTakeDamage = true;
                }
                else
                {
                    NPC.dontTakeDamage = false;
                }
            }


            ScreenIntervals = allNodes.Count;

            // --- state machine ---
            switch (currentState)
            {
                case AIState.Idle:

                    break;
                case AIState.Pikes:
                    {
                        OrbitCenter = player.Center;
                        Pikes(300f, 0.05f, OrbitCenter);
                        break;
                    }
            }
        }

        public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            var boss = Main.npc.FirstOrDefault(n => n.active && n.type == ModContent.NPCType<WyvernCorpseHead>());
            if (boss?.ModNPC is WyvernCorpseHead Head)
            {
                int idx = Head.iNodes.FindIndex(n => n.whoAmI == NPC.whoAmI);
                if (idx >= 0 && Head.NodeShakeTimers != null && idx < Head.NodeShakeTimers.Length)
                    Head.NodeShakeTimers[idx] = 0;
            }
        }

        public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            var boss = Main.npc.FirstOrDefault(n => n.active && n.type == ModContent.NPCType<WyvernCorpseHead>());
            if (boss?.ModNPC is WyvernCorpseHead Head)
            {
                int idx = Head.iNodes.FindIndex(n => n.whoAmI == NPC.whoAmI);
                if (idx >= 0 && Head.NodeShakeTimers != null && idx < Head.NodeShakeTimers.Length)
                    Head.NodeShakeTimers[idx] = 0;
            }
        }

        public override void OnKill()
        {
            var boss = Main.npc.FirstOrDefault(n => n.active && n.type == ModContent.NPCType<WyvernCorpseHead>());
            if (boss?.ModNPC is WyvernCorpseHead Head)
            {
                int idx = Head.iNodes.FindIndex(n => n.whoAmI == NPC.whoAmI);
                Head.iNodes.RemoveAt(idx);
            }
        }


        public int PikeCount = 0;
        public void Pikes(float radius, float speed, Vector2 center)
        {
            Player player = Main.player[NPC.target];
            Vector2 direction = player.Center - NPC.Center;
            if (direction != Vector2.Zero)
                direction.Normalize();

            // gentle glide speed
            NPC.velocity = direction * 6f;

            if (Main.GameUpdateCount % 180 == 0)
            {
                SoundEngine.PlaySound(new SoundStyle("Talid/Assets/Audio/Scholar/ShieldActivate", 3) with { PitchVariance = 0.4f });
                Opus.RadialSpreadProjectileRandom(ModContent.ProjectileType<NodeBossDistendedPike>(), Main.rand.Next(2, 5), NPC.Center, NPC.damage / 2, 7, 20);
                PikeCount++;
            }

            if (PikeCount >= 4)
            {
                currentState = AIState.Slam;
                PikeCount = 0;
            }
        }
    }

    
    
}