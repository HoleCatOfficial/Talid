using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Talid.Content.Equips.ScepterAccessories
{
    public class DiabolicScroll : LateHardmodeScroll
    {
        public override void SetStaticDefaults()
        {
            DTUtils.NoUpgradeStack[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 30;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<DiabolicScrollPlayer>().Active = false;
        }
    }

    public class DiabolicScrollPlayer : ModPlayer
    {
        public bool Active = false;

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (proj.DamageType.CountsAsClass<ScepterClass>() && proj.ModProjectile is not ThrownScepter && Active)
            {
                if (Main.rand.NextBool(4))
                {
                    Projectile.NewProjectile(proj.GetSource_FromAI(), proj.Center, Vector2.Zero, ModContent.ProjectileType<DiabolicScrollBlast>(), proj.damage / 4, 1, Player.whoAmI);
                }
            }
        }
    }
}