using Microsoft.Xna.Framework;
using Mono.Cecil;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ModLoader;
using static System.Net.Mime.MediaTypeNames;

namespace Talid.Content.Equips.ScepterAccessories
{
    public class FrozenFireScroll : PreHardmodeScroll
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 30;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.ThrownScepterEffects().Add(new FrozenFireScrollEffect());
        }
    }

    public class FrozenFireScrollEffect : ThrownScepterEffect
    {
        public override string Name => "FrozenFire";

        int c = 0;
        public override void ConstantEffect(Projectile projectile)
        {
            if (projectile.ModProjectile is ThrownScepter sc)
            {
                if (sc.existenceTimer % 10 == 0)
                {
                    SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/BurnMagic") { MaxInstances = 0, Pitch = 0.7f, PitchVariance = 0.5f }, projectile.Center);
                    Projectile.NewProjectile(projectile.GetSource_FromAI(), projectile.Center, projectile.velocity * 0.3f, ModContent.ProjectileType<FrostfireSwirl>(), projectile.damage, 4, projectile.owner);
                }
            }
        }
    }
}