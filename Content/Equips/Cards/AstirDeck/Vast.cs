using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.Equips.Cards.AstirDeck
{
    public class Vast : CardItem
    {
        public override string CardName => "Sola";
        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 24;
            Item.maxStack = 1;
            Item.value = 1;
            Item.accessory = true;
            Item.rare = ItemRarityID.Blue;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (player.TryGetModPlayer<VastPlayer>(out var vast))
            {
                vast.Active = true;
            }
        }
    }

    public class VastPlayer : ModPlayer
    {
        public bool Active = false;

        public override void ResetEffects()
        {
            Active = false;
        }

        public override void PostUpdateEquips()
        {
        
        }

        public override void ModifyFishingAttempt(ref FishingAttempt attempt)
        {
            if (Active && !attempt.crate)
            {
                if (Main.rand.Next(100) < 20)
                {
                    attempt.crate = true;
                }
            }
        }

        public override void GetFishingLevel(Item fishingRod, Item bait, ref float fishingLevel)
        {
            if (Active)
            {
                fishingLevel += 0.33f;
            }
        }
    }
}
