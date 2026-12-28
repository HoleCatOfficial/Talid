using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.ThrowerItems
{
    public class TidalShiv : ModItem
    {

        public override void SetStaticDefaults()
        {

        }
        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 44;
            Item.rare = ItemRarityID.Expert;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = DTAssetLib.SwordSounds.RuneSong with { Pitch = 0.6f, PitchVariance = 0.3f, MaxInstances = 0 };
            Item.knockBack = 6;
            Item.autoReuse = true;
            Item.damage = 65;
            Item.DamageType = DamageClass.Throwing;
            Item.crit = 10;
            Item.shoot = ModContent.ProjectileType<TidalShivThrown>();
            Item.shootSpeed = 8f;
            Item.noUseGraphic = true;
        }

        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] < 3;
        }

    }
}
