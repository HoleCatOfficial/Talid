using System;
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
using Terraria.Localization;
using Terraria.ModLoader;

namespace Talid.Content.Entities
{
    // These three class showcase usage of the WormHead, WormBody and WormTail classes from Worm.cs
    internal class DarkGluttonHead : WormHead
    {
        public override int BodyType => ModContent.NPCType<DarkGluttonBody>();

        public override int TailType => ModContent.NPCType<DarkGluttonTail>();

        SoundStyle Roar = new SoundStyle("Talid/Assets/Audio/DPRoar") // The sound played when the worm roars, can be overridden by the tail or body if desired
        {
            Volume = 0.3f,
            PitchVariance = 1f,
            MaxInstances = 0
        };
        SoundStyle Kill = new SoundStyle("Talid/Assets/Audio/DPKill") // The sound played when the worm roars, can be overridden by the tail or body if desired
        {
            Volume = 0.3f,
            PitchVariance = 1f,
            MaxInstances = 0
        };

        public override void SetStaticDefaults()
        {
            immunities();
            var drawModifier = new NPCID.Sets.NPCBestiaryDrawModifiers()
            { 

            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, drawModifier);
            Banner = Type;
            BannerItem = Mod.Find<ModItem>("Item_DarkGluttonBanner").Type;
        }

        public void immunities()
        {
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<ShimmeringFlames>()] = true;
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
        public override void SetDefaults()
        {

            // Head is 10 defense, body 20, tail 30.
            NPC.CloneDefaults(NPCID.DiggerHead);
            //NPC.width = 10;
            NPC.lifeMax = 540;
            NPC.life = 540;
            NPC.defense = 30;
            NPC.aiStyle = -1;
            NPC.HitSound = SoundID.NPCHit12;
            NPC.DeathSound = Kill;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            // We can use AddRange instead of calling Add multiple times in order to add multiple items at once
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[] {
                new FlavorTextBestiaryInfoElement(DTUtils.GetModNPCLocalizationEntry(this, 1)),
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Talid.Extras.ShadeWorldCommonBestiary")),
            });

            bestiaryEntry.Info.AddRange([
				// Sets the spawning conditions of this NPC that is listed in the bestiary.
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheCorruption
            ]);
        }

        public float BestiaryY = 0f;
        public int UD = -1;
        public int BestiaryTime = 0;

        /*
        I have brought in the Calamity Mod bestiary wiggler.
        Goal: Replicate behaviour without directly copying code.

        This will be reference material and I have brought it into the file so that I can annotate it.
       
        
        public static bool DrawAnimatedBestiaryWorm(SpriteBatch spriteBatch, NPC npc, Color drawColor, Texture2D headTexture, Texture2D[] bodyTextures, int segmentCount, int segmentSpacing, float rotationStrength, Vector2 baseOffset, int animationSpeed, float range, float headOffset = 0, float headSpeedOffset = 0, bool flip = false)
        {
            //take care of the dummy NPC's framing as needed.
            npc.frame = headTexture.Frame();
            // Buffers the segment position and rotations
            float offset = -0.2f;
            float startX = baseOffset.X;
            float startY = baseOffset.Y;
            SpriteEffects fx = flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            //The internal timer that runs the actual wiggle function.
            float wormTimer = npc.Calamity().bestiaryWormTimer;
            // Draw the body segments
            for (int i = segmentCount; i > 0; i--)
            {
                // The first segment is slightly closer to keep up with the head
                float bodyOffset = i == 1 ? i * segmentSpacing * 0.4f : i * segmentSpacing - segmentSpacing * 0.5f;

                // If there's only one texture passed in, use it for all segments
                // If two are passed in, alternate between them
                // If more are passed in, each iteration must correspond to a texture
                Texture2D toUse = bodyTextures.Length == 1 ? bodyTextures[0] : bodyTextures.Length == 2 ? (i % 2 == 0 ? bodyTextures[0] : bodyTextures[1]) : bodyTextures[i - 1];
               
                //First the Sine of the incrementing timer is derived for the base of the wave.
                //Adding the offset based on the current segment makes sure that all the members follow with a delay instead of all moving in unison.
                //This wave value is then multiplied by the range to increase its amplitude to the value needed.
                //The final Y value is an offset, so it is added to the initial Y offset.
                float YValue = MathF.Sin((wormTimer + (offset * i)) * animationSpeed) * range + startY;

                spriteBatch.Draw(toUse, npc.position + new Vector2(startX + bodyOffset, YValue), toUse.Frame(1, 1, 0, 0), npc.GetAlpha(drawColor), npc.rotation - MathHelper.PiOver2 - MathF.Cos((wormTimer + offset * i) * animationSpeed) * MathHelper.PiOver4 * rotationStrength, toUse.Size() / 2, npc.scale, fx, 0f);
            }
            // Draw the head

            //
            float HeadYValue = MathF.Sin((wormTimer - headSpeedOffset) * animationSpeed) * range + startY;

            //The rotation of the NPC is the basis, but for the dummy it usually is just zero.
            //Since the head texture is often vertically oriented, it is turned to its side.
            //The actual rotation magic happens using Cosine.
            //The cosine of the Timer minus the "Head Speed Offset" (I don't quite understand what that does just yet) is multiplied by the animation speed used for the body.
            //MathHelper.PiOver4 is used as a foundational minimum. It could be any value and work about the same.
            //rotationStrength is the real magic.

            float HeadRotation = npc.rotation - MathHelper.PiOver2 - MathF.Cos((wormTimer - headSpeedOffset) * animationSpeed) * MathHelper.PiOver4 * rotationStrength;

            spriteBatch.Draw(headTexture, npc.position + new Vector2(startX + headOffset, YValue), npc.frame, npc.GetAlpha(drawColor), HeadRotation, new Vector2(headTexture.Width * 0.5f, headTexture.Height), npc.scale, fx, 0f);

            return false;
        }
        */

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                //This is derived from the Calamity Mod worm bestiary code, but is original, and is founded on an understanding of how it works, demonstrated by my annotations.
                BestiaryTime++;
                Texture2D HeadTex = TextureAssets.Npc[Type].Value;
                Texture2D BodyTex = TextureAssets.Npc[BodyType].Value;
                Texture2D TailTex = TextureAssets.Npc[TailType].Value;

                //The basis of the worm wiggle is all just Sine and Cosine.
                //Getting the sine of an incrementing number returns an oscillating value between 1 and -1.

                //Getting the sine of the incrementing number multiplied by a modifier value such as AnimSpeed will
                //produce the same motion at a different speed, since you are changing the speed at which the number increments.

                //To increase the amplitude of the sine wave, you simply multiply it by the absolute value of the desired amplitude.
                //In this case, the amplitude is 25, so the resulting sine value will oscillate between 25 and -25.

                //As can be seen, this oscillating value is best fit to be the Y offset for the position of a body segment.

                float Amplitude = 25f;
                float AnimSpeed = 0.05f;
                float RotStrength = 0.4f;

                float HeadSpeed = 0.6f;
                float HeadY = MathF.Sin((BestiaryTime) * AnimSpeed) * Amplitude;

                float BodyLag = -4.5f;

                //This code runs the body and is a rehash of the head code. Go read the below code first.
                for (int i = 1; i < 8; i++)
                {
                    //The trickiness to overcome with the segment rotation is getting them to follow the oscillation the same but at different times.

                    //Seeing as we know that an incrementing number produces a wave of a certain period, if we add to the incremented value without changing how fast it increments,
                    //we should be able to shift the period of the wave.

                    float BodyY = MathF.Sin((BestiaryTime + (BodyLag * i)) * AnimSpeed) * Amplitude;

                    
                    float BodyRot = -MathHelper.PiOver2 - MathF.Cos((BestiaryTime + ((BodyLag - 0.3f) * i)) * AnimSpeed) * MathHelper.PiOver4 * RotStrength;

                    Main.EntitySpriteDraw(BodyTex, NPC.Center + new Vector2(-40 + (25 * i), BodyY), null, Color.White, BodyRot, BodyTex.Size() / 2, NPC.scale, SpriteEffects.None);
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

                Main.EntitySpriteDraw(HeadTex, NPC.Center + new Vector2(-40, HeadY), null, Color.White, HeadRot, HeadTex.Size() / 2, NPC.scale, SpriteEffects.None);


                return false;
            }

            return true;
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            if (CorruptionModificationSystem.TenebrisSpawnRequirements(spawnInfo))
            {
                return 0.5f;
            }
            return 0f;
        }

        public override void OnSpawn(IEntitySource source)
        {

            base.OnSpawn(source);
        }

        public override void Init()
        {
            // Set the segment variance
            // If you want the segment length to be constant, set these two properties to the same value
            MinSegmentLength = 10;
            MaxSegmentLength = 20;

            CommonWormInit(this);
        }

        // This method is invoked from ExampleWormHead, ExampleWormBody and ExampleWormTail
        public static void CommonWormInit(Worm worm)
        {
            // These two properties handle the movement of the worm
            worm.MoveSpeed = 5.5f;
            worm.Acceleration = 0.045f;
        }

        Vector2 chargeDirection;
        bool charging = false;
        int chargeWindup = 30;
        int chargeDuration = 60;
        float chargeSpeed = 16f;
        float turnRate = 0.02f; // low = overshoot

        public bool MistakeFixed = false;
        public override void AI()
        {
            NPC.TargetClosest();
            if (MistakeFixed == false)
            {
                NPC.lifeMax = 1600;
                NPC.life = 1600;
                NPC.defense = 80;
                MistakeFixed = true;
            }

            Color[] Colors = new Color[]
            {
                ColorLib.TenebrisBeige,
                ColorLib.TenebrisBlue,
                ColorLib.TenebrisMagenta
            };

            if (Main.rand.NextBool(40))
            {
                Dust.NewDust(NPC.Center, 50, 50, DustID.FireworksRGB, NPC.velocity.X * 0.4f, NPC.velocity.Y * 0.4f, 100, Colors[Main.rand.Next(Colors.Length)], Main.rand.NextFloat(0.01f, 1.0f));
            }

            Player player = Main.player[NPC.target];

            // --- TURNING OUTSIDE OF CHARGES ---
            if (!charging)
            {
                float desiredAngle = NPC.AngleTo(player.Center);
                float currentAngle = NPC.velocity.ToRotation();

                // soft turning toward the player
                float newAngle = currentAngle.AngleTowards(desiredAngle, MathHelper.ToRadians(4));
                NPC.aiStyle = NPCAIStyleID.Worm;
            }

            // --- CHARGE TRIGGER ---
            if (!charging && NPC.Distance(player.Center) < 400f)
            {
                NPC.aiStyle = -1;
                chargeDirection = Vector2.Normalize(player.Center - NPC.Center);
                charging = true;
                chargeWindup = 10;    // short delay before burst
                SoundEngine.PlaySound(Roar, NPC.Center);
            }

            // --- WINDUP ---
            if (charging && chargeWindup > 0)
            {
                chargeWindup--;
                if (chargeWindup == 0)
                {
                    // commit to a direction
                    NPC.velocity = chargeDirection * chargeSpeed;
                }
            }

            // --- ACTIVE CHARGE ---
            if (charging && chargeWindup == 0)
            {
                chargeDuration--;

                // VERY slight steering, but not enough to prevent overshoot
                float desiredAngle = chargeDirection.ToRotation();
                float newAngle = NPC.velocity.ToRotation().AngleTowards(desiredAngle, turnRate);
                NPC.velocity = newAngle.ToRotationVector2() * chargeSpeed;

                if (Main.GameUpdateCount % 10 == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item20, NPC.Center);

                    if (!TalidMod.EternityIsActive)
                    {


                        Projectile Fire = Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center, NPC.velocity, ModContent.ProjectileType<TenebrisFlamesHostile_NoHoming>(), 20, 0f, ai2: 4);
                        Fire.timeLeft = 60;
                    }
                    else
                    {
                        Projectile Bomb = Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<DarkGluttonTrail>(), 100, 0f);
                    }
                }

                if (chargeDuration <= 0)
                {
                    charging = false;
                    chargeDuration = 35;
                    NPC.velocity *= 0.4f; // slow down after missing
                }
            }


        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ShadeParticle>(), 3, 4, 17));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ShimmeringSludge>(), 4, 2, 9));
            npcLoot.Add(ItemDropRule.Common(ItemID.SoulofNight, 1, 8, 20));
        }
    }

    internal class DarkGluttonBody : WormBody
    {
        public override void SetStaticDefaults()
        {
            immunities();
            NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Hide = true // Hides this NPC from the Bestiary, useful for multi-part NPCs whom you only want one entry.
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, value);
            NPCID.Sets.RespawnEnemyID[NPC.type] = ModContent.NPCType<DarkGluttonHead>();
        }

        public void immunities()
        {
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<ShimmeringFlames>()] = true;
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

        public override void SetDefaults()
        {
            NPC.CloneDefaults(NPCID.DiggerBody);
            NPC.lifeMax = 240;
            NPC.life = 240;
            NPC.defense = 30;
            NPC.aiStyle = -1;
        }


        public override void OnSpawn(IEntitySource source)
        {
            NPC.life = 240;
            base.OnSpawn(source);
        }
        public override void Init()
        {
            DarkGluttonHead.CommonWormInit(this);
        }

        public bool MistakeFixed = false;
        public override void AI()
        {
            if (MistakeFixed == false)
            {
                NPC.lifeMax = 1600;
                NPC.life = 1600;
                NPC.defense = 80;
                MistakeFixed = true;
            }
            Color[] Colors = new Color[]
            {
                ColorLib.TenebrisBeige,
                ColorLib.TenebrisBlue,
                ColorLib.TenebrisMagenta
            };

            if (Main.rand.NextBool(40))
            {
                Dust.NewDust(NPC.Center, 50, 50, DustID.TintableDustLighted, NPC.velocity.X * 0.4f, NPC.velocity.Y * 0.4f, 100, Colors[Main.rand.Next(Colors.Length)], Main.rand.NextFloat(0.01f, 1.0f));
            }
            base.AI();
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ShadeParticle>(), 3, 4, 17));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ShimmeringSludge>(), 4, 2, 9));
        }
    }

    internal class DarkGluttonTail : WormTail
    {
        public override void SetStaticDefaults()
        {
            immunities();
            NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Hide = true // Hides this NPC from the Bestiary, useful for multi-part NPCs whom you only want one entry.
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, value);
            NPCID.Sets.RespawnEnemyID[NPC.type] = ModContent.NPCType<DarkGluttonHead>();
        }

        public void immunities()
        {
            NPCID.Sets.SpecificDebuffImmunity[Type][ModContent.BuffType<ShimmeringFlames>()] = true;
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

        public override void SetDefaults()
        {
            NPC.CloneDefaults(NPCID.DiggerTail);
            NPC.lifeMax = 240;
            NPC.life = 240;
            NPC.defense = 30;
            NPC.aiStyle = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            NPC.life = 240;
            base.OnSpawn(source);
        }

        public override void Init()
        {

            DarkGluttonHead.CommonWormInit(this);
        }

        public bool MistakeFixed = false;
        public override void AI()
        {
            if (MistakeFixed == false)
            {
                NPC.lifeMax = 1600;
                NPC.life = 1600;
                NPC.defense = 80;
                MistakeFixed = true;
            }
            Color[] Colors = new Color[]
            {
                ColorLib.TenebrisBeige,
                ColorLib.TenebrisBlue,
                ColorLib.TenebrisMagenta
            };

            if (Main.rand.NextBool(40))
            {
                Dust.NewDust(NPC.Center, 50, 50, DustID.TintableDustLighted, NPC.velocity.X * 0.4f, NPC.velocity.Y * 0.4f, 100, Colors[Main.rand.Next(Colors.Length)], Main.rand.NextFloat(0.01f, 1.0f));
            }
        }
    }
}