using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.Graphics.Pixelation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using OpusLib.Content.Helpers;
using OpusLib.Content.Particles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Projectiles.player.Accessory
{
    public class DiabolicScrollBlast : ModProjectile
    {
        public override string Texture => DTUtils.NoTexture;
        public override void SetStaticDefaults()
        {

        }

        public override void SetDefaults()
        {

            Projectile.width = 128;
            Projectile.height = 128;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 90;
            Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            Projectile.extraUpdates = 12;
        }

        public override bool PreDraw(ref Color lightColor)
        {

            return false;
        }

        public SoundStyle Burst = SoundID.Item74 with { PitchVariance = 0.2f, Pitch = -0.4f };


        public override void OnSpawn(IEntitySource source)
        {
            SoundEngine.PlaySound(Burst, Projectile.Center);
        }
        public override void AI()
        {
            Fire fire = new();
            fire.PrepareFire(Projectile.Center, Main.rand.NextVector2Circular(4, 4), DTUtils.RandomDirection(2), Main.rand.NextFloat(0.1f, 1f), ColorLib.HellFire, 0.7f, 20, FireDrawMode.Additive, PixelLayer.AboveTiles);
            ParticleEngine.Particles.Add(fire);
        }
    }
}
  
