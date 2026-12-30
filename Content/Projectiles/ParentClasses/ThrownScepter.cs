using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Helpers;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.ParentClasses
{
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
    // For a long time now, there have been absolute messes of classes, such as ThrownScepter and NightmareRoseBoss, that I've wanted a good excuse to tackle.
    // With the K1 initiative, I got my chance.
    // Also wanting to add the Brimstone Scroll in the Calamity DLC but realizing that it's gonna be a pain in the ass unless I add cross-mod support in the form
    // of a more verbose system.

    /// <summary>
    /// This class describes an effect that can be triggered by projectiles inheriting from the ThrownScepter class.
    /// <br/> All methods run no code of their own.
    /// </summary>
    public abstract class ThrownScepterEffect()
    {

        /// <summary>
        /// Used for debug purposes and lookup.
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// Called every tick in AI(). Keep that in mind.
        /// </summary>
        public virtual void ConstantEffect(Projectile projectile)
        {

        }

        /// <summary>
        /// Called once when the scepter enters its return state.
        /// <br/> This also means that it will trigger when colliding with an enemy and/or when hitting a tile.
        /// </summary>
        public virtual void ReturnEffect(Projectile projectile)
        {

        }

        /// <summary>
        /// Called once when the scepter collides with a tile.
        /// </summary>
        /// <param name="oldVelocity"> The velocity of the scepter during the previous tick. </param>
        public virtual void TileCollideEffect(Projectile projectile, Vector2 oldVelocity)
        {

        }

        /// <summary>
        /// Called every time the scepter collides with an NPC.
        /// </summary>
        /// <param name="target"> the NPC being hit </param>
        /// <param name="info"></param>
        public virtual void HitNPCEffect(Projectile projectile, NPC target, NPC.HitInfo info)
        {

        }
    }

    


    //While ideally I would have made this into an abstract class, that would have broken all existing scepters.
    // I dont quite feel like uprooting this entire thing right now, so I won't.

    /// <summary>
    /// The base class for all Thrown Scepter projectiles.
    /// Handles all behaviour for scrolls and armor set effects.
    /// </summary>
    public class ThrownScepter : ModProjectile
    {
        public Color ThemeColor;
        public int WidthDim;
        public int HeightDim; 
        public int DustType = -1;
        public Color DustColor = Color.White;
        public  bool IgnoresLight = false;

        
        
        public int State { get; private set; } = 0;
        public int flightTime { get; private set; } = 0;
        public int HitCount { get; private set; } = 0;
        public int soundCooldown { get; private set; } = 0;
        public int existenceTimer { get; private set; } = 0;
        public int TileCollisions { get; private set; } = 0;
        public float TileCollideFXTimer { get; private set; } = 0f;

        public bool ArmorSetHelper_AetherianShimmerEffects = false;

        public Player Owner => Main.player[Projectile.owner];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 100;
            ProjectileID.Sets.TrailingMode[Type] = 3;
        }

        public override void SetDefaults()
        {
            //All thrown scepters have the dimensions of one tile for collision purposes.
            //NPC collision is handled separately using WidthDim and HeightDim.
            Projectile.width = 16;
            Projectile.height = 16;

            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 9000;
            Projectile.DamageType = ModContent.GetInstance<ScepterClass>();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
            Projectile.netImportant = true;
            Projectile.tileCollide = true;
        }

        public virtual Asset<Texture2D> GlowMask { get; set; } = null;

        public void DrawWind()
        {
            Vector2 Size = new Vector2(WidthDim, HeightDim);
            if (State == 0)
            {
                Main.EntitySpriteDraw(DTAssetLib.Cyclone(1).Value, Projectile.Center - Main.screenPosition, null, ThemeColor with { A = 0 } * 0.4f, Projectile.rotation, DTAssetLib.Cyclone(1).Value.Size() / 2, DTAssetLib.Cyclone(1).Value.ScaleRingTextureToMatchRadius(Size.Length(), 296) * Projectile.scale * 0.5f, SpriteEffects.FlipHorizontally, 0);
            }
            else
            {
                Main.EntitySpriteDraw(DTAssetLib.Cyclone(1).Value, Projectile.Center - Main.screenPosition, null, ThemeColor with { A = 0 } * 0.4f, Projectile.rotation, DTAssetLib.Cyclone(1).Value.Size() / 2, DTAssetLib.Cyclone(1).Value.ScaleRingTextureToMatchRadius(Size.Length(), 296) * Projectile.scale * 0.5f, SpriteEffects.None, 0);
            }

            Main.EntitySpriteDraw(DTAssetLib.BloomRing.Value, Projectile.Center - Main.screenPosition, null, ThemeColor with { A = 0 } * 0.4f, Projectile.rotation, DTAssetLib.BloomRing.Value.Size() / 2, DTAssetLib.BloomRing.Value.ScaleRingTextureToMatchRadius(Size.Length(), 73) * Projectile.scale * 0.5f, SpriteEffects.None, 0);
        }

        public override bool PreDraw(ref Color lightColor)
        {

            Vector2 Size = new Vector2(WidthDim, HeightDim);
            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D projectileTexture = TextureAssets.Projectile[Projectile.type].Value;

            if (!ArmorSetHelper_AetherianShimmerEffects)
            {

                DrawWind();

                Main.EntitySpriteDraw(projectileTexture, Projectile.Center - Main.screenPosition, null, IgnoresLight ? Color.White : lightColor, Projectile.rotation, projectileTexture.Size() / 2, Projectile.scale, SpriteEffects.None, 0);

                if (GlowMask != null)
                {
                    Main.EntitySpriteDraw(GlowMask.Value, Projectile.Center - Main.screenPosition, null, Color.White, Projectile.rotation, GlowMask.Value.Size() / 2, Projectile.scale, SpriteEffects.None, 0);
                }
            }
            else
            {
                Opus.StartSpriteBatchWithBlending(spriteBatch, BlendState.Additive, SpriteSortMode.Immediate);

                DrawWind();

                Main.EntitySpriteDraw(projectileTexture, Projectile.Center - Main.screenPosition, null, OpusColorUtils.Pastel(Main.DiscoColor, 0.4f) with { A = 0 } * 0.6f, Projectile.rotation, projectileTexture.Size() / 2, Projectile.scale, SpriteEffects.None, 0);

                Opus.ReturnToDefaultDrawing(spriteBatch);
            }

            float Width = WidthDim * Projectile.scale;
            float Height = WidthDim * Projectile.scale;

            Rectangle DamageHitbox = Utils.CenteredRectangle(Projectile.Center, new Vector2(Width, Height));

            //Utils.DrawRect(spriteBatch, DamageHitbox, Color.Red);
            return false;
        }

        public override void AI()
        {
            existenceTimer++;
            Projectile.scale = 1f * Owner.GetAdjustedItemScale(Owner.HeldItem);

            Sounds();

            if (TileCollideFXTimer > 0)
            {
                TileCollideFXTimer -= 1f;
            }

            foreach (ThrownScepterEffect effect in Owner.GetModPlayer<ScrollManager>().CurrentThrownEffects)
            {
                effect.ConstantEffect(Projectile);
            }

            returningTileCollision();

            Projectile.rotation += (Projectile.velocity.Length() * 0.03f) * Projectile.direction;
            OldRotations.Add(Projectile.rotation);

            if (!DTOptimizationsConfig.instance.DisableExcessDusts)
            {
                DustSpawn();
            }

            if (State == 0)
            {

                flightTime++;
                float returnDelayMultiplier = 1f + (Owner.ScepterClass().Range * 0.01f);
                int baseFlightTime = 60;
                if (flightTime >= baseFlightTime * returnDelayMultiplier)
                {
                    if (DTConfig.instance.EnableDebugMessages)
                    {
                        Main.NewText($"Range: {Owner.ScepterClass().Range}, FlightTime: {flightTime}, Multiplier: {returnDelayMultiplier}");
                    }
                    returnspeed = 24f;
                    State = 1;
                }
            }

            if (State == 1)
            {

                if (!OnReturnFlag)
                {
                    foreach (ThrownScepterEffect effect in Owner.GetModPlayer<ScrollManager>().CurrentThrownEffects)
                    {
                        effect.ReturnEffect(Projectile);
                    }
                    OnReturn();
                    OnReturnFlag = true;
                }
                ArmCatchAnimate(Owner);

                Projectile.SmoothMoveToPoint(Owner.MountedCenter, returnspeed * (Owner.ScepterClass().ThrowSpeedModifier), 100);

                // If close enough, remove the projectile
                if (Projectile.Distance(Owner.Center) < 50) // 8 pixels radius
                {
                    HitCount = 0;
                    existenceTimer = 0;
                    Projectile.Kill();
                }
            }

            DefaultBehaviour();
            EnchantmentVisuals();
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float Width = WidthDim * Projectile.scale;
            float Height = WidthDim * Projectile.scale;

            Rectangle DamageHitbox = Utils.CenteredRectangle(Projectile.Center, new Vector2(Width, Height));

            return targetHitbox.Intersects(DamageHitbox);
        }

        public virtual Rectangle EnchantmentVisuals(int Width = 16, int Height = 16)
        {
            Rectangle hitbox = Projectile.Hitbox;
            Vector2 localOffset = new Vector2(
                (hitbox.Width / 2f) - (Width / 2f),
                -(hitbox.Height / 2f) + (Height / 2f)
            );
            Vector2 rotatedOffset = localOffset.RotatedBy(Projectile.rotation);

            Vector2 rectCenter = Projectile.Center + rotatedOffset;

            return new Rectangle(
                (int)(rectCenter.X - Width / 2f),
                (int)(rectCenter.Y - Height / 2f),
                Width,
                Height
            );
        }

        public virtual Rectangle EnchantmentVisuals2(int Width = 16, int Height = 16)
        {
            Rectangle hitbox = Projectile.Hitbox;
            Vector2 localOffset = new Vector2(-(hitbox.Width / 2f) + (Width / 2f), (hitbox.Height / 2f) - (Height / 2f));
            Vector2 rotatedOffset = localOffset.RotatedBy(Projectile.rotation);

            Vector2 rectCenter = Projectile.Center + rotatedOffset;

            return new Rectangle(
                (int)(rectCenter.X - Width / 2f),
                (int)(rectCenter.Y - Height / 2f),
                Width,
                Height
            );
        }



        public virtual void OnReturn()
        {
            
        }

        public bool OnReturnFlag = false;
        List<float> OldRotations = new();
        float returnspeed = 12f;

        void Sounds()
        {
            soundCooldown++;

            if (soundCooldown % 30 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item169);
            }
        }

        void returningTileCollision()
        {
            if (Projectile.Distance(Owner.Center) < 25 || ArmorSetHelper_AetherianShimmerEffects)
            {
                Projectile.tileCollide = false;
            }
            else
            {
                Projectile.tileCollide = true;
            }
        }

        void DustSpawn()
        {

            if (DustType > -1)
            {
                if (Main.rand.NextBool(3) && !ArmorSetHelper_AetherianShimmerEffects)
                {
                    Dust dust = Dust.NewDustPerfect(Projectile.Center, DustType, Projectile.velocity * 0.2f, 100, DustColor, 1.2f);
                    dust.noGravity = true;
                }
                else if (Main.rand.NextBool(3) && ArmorSetHelper_AetherianShimmerEffects)
                {
                    Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.TintableDustLighted, Projectile.velocity * 0.2f, 100, OpusColorUtils.Pastel(Main.DiscoColor, 0.4f), 1.2f);
                    dust.noGravity = true;
                }
            }

        }

        public virtual void DefaultBehaviour()
        {
            
        }

        public override void OnKill(int timeLeft)
        {
            if (State == 0 && TileCollisions >= 5)
            {
                if (DTOptimizationsConfig.instance.DisableExcessDusts)
                {
                    for (int u = 0; u < 6; u++)
                    {
                        if (DustType > -1)
                        {
                            Dust.NewDustPerfect(Projectile.Center, DustType, Main.rand.NextVector2CircularEdge(60, 60), 0, DustColor, 1.35f);
                        }
                    }
                }
            }
            State = 0;
        }

        public void ArmCatchAnimate(Player player)
        {
            // Calculate the direction vector from the player to the projectile
            Vector2 directionToProjectile = Projectile.Center - player.Center;

            // Normalize the direction vector to get a unit vector
            directionToProjectile.Normalize();

            // Calculate the angle between the player's direction and the direction to the projectile
            float angleDifference = MathHelper.WrapAngle(directionToProjectile.ToRotation() - player.direction * MathHelper.PiOver2);

            // Adjust arm rotation based on the player's facing direction
            if (player.direction == 1)
            {
                // Player is facing right, so we use the angle difference as is
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, angleDifference);
            }
            else if (player.direction == -1)
            {
                // Player is facing left, so flip the angle by pi (180 degrees) to reach the opposite direction
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, angleDifference + MathHelper.Pi);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Confused, 120);
            SoundEngine.PlaySound(SoundID.Item175, Projectile.position);
            HitCount += 1;

            foreach(ThrownScepterEffect effect in Owner.GetModPlayer<ScrollManager>().CurrentThrownEffects)
            {
                effect.HitNPCEffect(Projectile, target, hit);
            }

            State = 1;
        }


        /// <summary>
        /// Use this for any tile collision effects. Always return base at the end so that the timer works right.
        /// </summary>
        public virtual void TileCollideEffects(ref Vector2 oldVelocity)
        {
            
        }

        private void CommonTileCollideEffects(ref Vector2 oldVelocity)
        {
            SoundStyle Break = new SoundStyle("Talid/Assets/Audio/TO_Break") with
            {
                PitchVariance = 0.5f
            };


            Projectile.CreateImpactExplosion2_FlailTileCollision(Projectile.Center, true, oldVelocity);

            Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Tink, Projectile.position);
            TileCollisions += 1;
            if (TileCollisions > 5)
            {
                SoundEngine.PlaySound(Break);
                Projectile.Kill();
                HitCount = 0;
                existenceTimer = 0;
                TileCollisions = 0;
            }

            if (DustType > -1)
            {
                for (int i = 0; i < 10; i++)
                {
                    Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustType, oldVelocity.X * 0.5f, oldVelocity.Y * 0.5f, 0, DustColor, 1.5f);
                    dust.noGravity = true;
                    dust.fadeIn = 1.5f;
                }
            }

            if (TileCollideFXTimer <= 0f)
            {
                foreach (ThrownScepterEffect effect in Owner.GetModPlayer<ScrollManager>().CurrentThrownEffects)
                {
                    effect.TileCollideEffect(Projectile, oldVelocity);
                }
                TileCollideFXTimer = ModContent.GetInstance<DTConfig>().ScepterTileCollsionsCooldown;
            }

            State = 1;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (!ArmorSetHelper_AetherianShimmerEffects)
            {
                CommonTileCollideEffects(ref oldVelocity);

                TileCollideEffects(ref oldVelocity);
            }

            return false;
        }

    }
}

