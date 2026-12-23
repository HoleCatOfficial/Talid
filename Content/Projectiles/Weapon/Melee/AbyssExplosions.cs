using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BreadLibrary.Core.Graphics.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.Weapon.Melee
{
    public class AbyssExplosion : ModProjectile
    {
        public override string Texture => DTUtils.NoTexture;
        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;

            Projectile.DamageType = DamageClass.Generic;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.DD2_KoboldExplosion, Projectile.Center);

            FireRing Explosion = new();
            Explosion.Prepare(Projectile.Center, Vector2.Zero, Color.OrangeRed, 0.04f, 0.001f, 0.15f, BlendState.Additive);
            ParticleEngine.BehindProjectiles.Add(Explosion);

            FireRing Explosion2 = new();
            Explosion2.Prepare(Projectile.Center, Vector2.Zero, Color.OrangeRed, 0.04f, 0.001f, 0.15f, BlendState.Additive);
            ParticleEngine.BehindProjectiles.Add(Explosion2);

            BloomRingSharp Ring1 = new();
            Ring1.Prepare(Projectile.Center, Vector2.Zero, Color.DarkRed, 0.1f, 0.001f, 1f, BlendState.Additive);
            ParticleEngine.BehindProjectiles.Add(Ring1);


            Opus.RingSpreadProjectile(ModContent.ProjectileType<AbyssFlame>(), 8, Projectile.Center, 40, Projectile.damage / 4, 7, 9, offset: Main.rand.NextFloat(MathHelper.TwoPi));
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<SoulErosion>(), 300);
            target.AddBuff(ModContent.BuffType<HaepiensInferno>(), 300);
            target.immune[Projectile.owner] = 0;
        }
    }

    public class AbyssExplosion2 : ModProjectile
    {
        public override string Texture => DTUtils.NoTexture;
        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;

            Projectile.DamageType = DamageClass.Generic;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(SoundID.DD2_KoboldExplosion, Projectile.Center);

            FireRing Explosion = new();
            Explosion.Prepare(Projectile.Center, Vector2.Zero, Color.OrangeRed, 0.04f, 0.001f, 0.3f, BlendState.Additive);
            ParticleEngine.BehindProjectiles.Add(Explosion);

            FireRing Explosion2 = new();
            Explosion2.Prepare(Projectile.Center, Vector2.Zero, Color.DarkRed, 0.04f, 0.001f, 0.3f, BlendState.Additive);
            ParticleEngine.BehindProjectiles.Add(Explosion2);

            BloomRing Ring1 = new();
            Ring1.Prepare(Projectile.Center, Vector2.Zero, Color.OrangeRed * 0.5f, 0.1f, 0.05f, 1f, BlendState.Additive);
            ParticleEngine.BehindProjectiles.Add(Ring1);

            BloomRingSharp Ring2 = new();
            Ring2.Prepare(Projectile.Center, Vector2.Zero, Color.DarkRed, 0.1f, 0.01f, BlendState.Additive);
            ParticleEngine.BehindProjectiles.Add(Ring1);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<SoulErosion>(), 300);
            target.AddBuff(ModContent.BuffType<HaepiensInferno>(), 300);
            target.immune[Projectile.owner] = 0;
        }
    }
}
