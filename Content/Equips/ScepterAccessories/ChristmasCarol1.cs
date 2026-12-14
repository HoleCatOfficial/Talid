using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Equips.ScepterAccessories
{
    public class ChristmasCarol1 : LateHardmodeScroll
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.width = 32;
            Item.height = 30;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.ThrownScepterEffects().Add(new ScepterPineNeedles());
        }
    }

    public class ScepterPineNeedles : ThrownScepterEffect
    {
        public override string Name => "PineNeedles";

        public override void ReturnEffect(Projectile projectile)
        {
            if (Main.rand.NextBool(5))
            {
                SoundEngine.PlaySound(SoundID.Item17, projectile.Center);
                for (int i = 0; i < 9; i++)
                {
                    Projectile.NewProjectile(projectile.GetSource_FromAI(), projectile.Center, Main.rand.NextVector2Circular(10f, 10f), ModContent.ProjectileType<PineNeedle>(), (int)(projectile.damage * 0.2f), 6, projectile.owner);
                }
            }
        }
    }
}