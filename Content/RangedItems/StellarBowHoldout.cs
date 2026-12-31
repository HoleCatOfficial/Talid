using BreadLibrary.Core.Graphics.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib.Content.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Talid.Content.RangedItems
{
    public class StellarBowHoldout : ModProjectile
    {
        public override string Texture => "Talid/Content/RangedItems/StellarBow";
        public override void SetStaticDefaults()
        {

        }
        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 72;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
        }

        SoundStyle ShootRegular = new SoundStyle($"Talid/Assets/Audio/StellarBow/StellarBowShoot", 3) with
        {
            PitchVariance = 0.2f,
            MaxInstances = 0
        };

        SoundStyle ShootEmpowered = new SoundStyle($"Talid/Assets/Audio/StellarBow/StellarBowEmpoweredShoot", 3) with
        {
            PitchVariance = 0.2f,
            MaxInstances = 0
        };

        public int ShotCount = 0;
        public int type = -1;
        public SoundStyle Shot;
        public enum State
        {
            Default,
            Empowered
        }
        public State state;

        public override void OnSpawn(IEntitySource source)
        {
            state = State.Default;
        }


        public int Charge = 0;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.velocity *= 0;
            // Lock projectile to player/cursor
            float holdDistance = 15f;
            Vector2 mountedCenter = player.MountedCenter;
            Vector2 toCursor = Main.MouseWorld - mountedCenter;
            toCursor.Normalize();
            Vector2 desiredPos = mountedCenter + toCursor * holdDistance;

            Projectile.Center = desiredPos;
            Projectile.rotation = toCursor.ToRotation();
            Projectile.direction = toCursor.X > 0 ? 1 : -1;


            if (player.HeldItem.type == ModContent.ItemType<StellarBow>() && player.controlUseItem && !player.dead && !player.CCed)
            {
                Projectile.timeLeft = 60;
                player.SetDummyItemTime(2);
                if (Charge < 60)
                {
                    Charge++;


                }

                StellarPointGlow pc = new();

                Vector2 outer = Projectile.Center + new Vector2(80, 0).RotatedBy(Projectile.AngleTo(Main.MouseWorld) + Main.rand.NextFloat(-0.4f, 0.4f));
                pc.Prepare(outer, outer.DirectionTo(Projectile.Center), 0.8f);
                ParticleEngine.Particles.Add(pc);


                if (Charge == 59)
                {
                    SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/ConstellationScarfReady") { MaxInstances = 0, PitchVariance = 0.2f }, Projectile.Center);

                    for (int i = 0; i < 13; i++)
                    {
                        StellarPointGlow p = new();
                        p.Prepare(Projectile.Center, Main.rand.NextVector2Circular(5f, 5f), 1f);
                        ParticleEngine.Particles.Add(p);
                    }

                    LerpingBloomRingSharp ring = new();
                    ring.Prepare(Projectile.Center, Vector2.Zero, ColorLib.StellarFireColormap, 0.05f, 0.01f, 1f);
                    ParticleEngine.Particles.Add(ring);

                }

            }
            else
            {
                for (int i = 0; i < 13; i++)
                {
                    StellarPointGlow p = new();
                    p.Prepare(Projectile.Center, Projectile.Center.DirectionTo(Main.MouseWorld).RotatedByRandom(1f) * Main.rand.NextFloat(1f, 3f), 1f);
                    ParticleEngine.Particles.Add(p);
                }

                if (Charge < 60)
                {
                    SoundEngine.PlaySound(ShootRegular, Projectile.Center);
                    Vector2 Launch = Projectile.rotation.ToRotationVector2() * 36;
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Launch, ModContent.ProjectileType<GalantineArrow>(), Projectile.damage, Projectile.knockBack, player.whoAmI);

                    Projectile.Kill();
                }
                else
                {

                    SoundEngine.PlaySound(ShootEmpowered, Projectile.Center);
                    SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/Constitution_Jab") { MaxInstances = 0, PitchVariance = 0.2f }, Projectile.Center);

                    LerpingBloomRingSharp ring = new();
                    ring.Prepare(Projectile.Center, Vector2.Zero, ColorLib.StellarFireColormap, 0.1f, 0.01f, 1.5f);
                    ParticleEngine.Particles.Add(ring);


                    LerpingBloomRingSharp ring2 = new();
                    ring2.Prepare(Projectile.Center, Vector2.Zero, ColorLib.StellarFireColormap, 0.05f, 0.01f, 1f);
                    ParticleEngine.Particles.Add(ring2);


                    BloomRingSharp ring3 = new();
                    ring3.Prepare(Projectile.Center, Vector2.Zero, Color.White, 0.05f, 0.002f, 0.4f, BlendState.Additive);
                    ParticleEngine.Particles.Add(ring3);


                    Vector2 Launch = Projectile.rotation.ToRotationVector2() * 36;
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, Launch, ModContent.ProjectileType<GalantineLanceFriendly>(), Projectile.damage * 2, Projectile.knockBack, player.whoAmI);



                    for (int r = 0; r < Main.rand.Next(3, 6); r++)
                    {
                        Vector2 LaunchRand = Launch.RotatedByRandom(1.35);
                        Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, LaunchRand, ModContent.ProjectileType<ConstitutionStarFriendly>(), Projectile.damage, Projectile.knockBack, player.whoAmI, ai2: 1);
                    }

                    Projectile.Kill();
                }

   
            }
        }


    }
}