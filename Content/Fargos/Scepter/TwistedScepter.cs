using FargowiltasSouls.Content.Items.Weapons.Challengers;
using Talid.Common;
using Talid.Content.Projectiles.Fargos;
using Talid.Content.Scepter;
using Talid.Rarity.Scepter;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Fargos.Scepter
{
    [ExtendsFromMod(DTCrossMod.FargosSoulsName)]
    [JITWhenModsEnabled(DTCrossMod.FargosSoulsName)]
    public class TwistedScepter : ScepterItem
    {
        public override int Width => 28;
        public override int Height => 28;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<GildedSceptre>();
        }

        public override void SetDefaults()
        {
            // First let the base class handle core setup
            base.SetDefaults();

            // Override stats unique to this scepter
            ShootDMG = 29;
            ShootCrit = 2;
            ThrowCrit = 8;
            KB = 8;
            AdditiveValue = Item.sellPrice(silver: 80);
            Rarity = ModContent.RarityType<PearlRarity>();

            // Assign projectile types
            ShootID = ModContent.ProjectileType<TwistedSpirit>();
            ThrowID = ModContent.ProjectileType<TwistedScepterThrown>();

            // Optional: change sounds
            ShootSound = SoundID.Item25;
            ThrowSound = SoundID.Item169;

            // Refresh defaults after overriding values
            base.SetDefaults();
        }
    }
}