using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Talid.Common.Systems
{
    public class PeacefulBubbleSystem : ModSystem
    {

        public static List<(int, int)> PotentialItems = new()
        {
            {(ItemID.CopperShortsword, 1)},
            {(ModContent.ItemType<Vast>(), 1)},
            {(ModContent.ItemType<TidalShiv>(), 1)},

            {(ItemID.WaterWalkingPotion, 3)},
            {(ItemID.WaterWalkingPotion, 2)},
            {(ItemID.WaterWalkingPotion, 1)},
            {(ItemID.GillsPotion, 3)},
            {(ItemID.GillsPotion, 2)},
            {(ItemID.GillsPotion, 1)},
            {(ItemID.SwiftnessPotion, 3)},
            {(ItemID.SwiftnessPotion, 2)},
            {(ItemID.SwiftnessPotion, 1)},
            {(ModContent.ItemType<BrineFlask>(), 3)},
            {(ModContent.ItemType<BrineFlask>(), 2)},
            {(ModContent.ItemType<BrineFlask>(), 1)},

            {(ItemID.LuckyCoin, 1)},
            {(ItemID.LuckyHorseshoe, 1)},


            {(ItemID.Bomb, 1)},
            {(ItemID.Bomb, 2)},
            {(ItemID.Bomb, 3)},
            {(ItemID.Bomb, 4)},

            {(ItemID.ApprenticeBait, 5)},
            {(ItemID.ApprenticeBait, 3)},
            {(ItemID.ApprenticeBait, 10)},
            {(ItemID.JourneymanBait, 5)},
            {(ItemID.JourneymanBait, 3)},
            {(ItemID.ChumBucket, 1)},

            {(ItemID.IronBroadsword, 1)},

            {(ItemID.Grenade, 1)},
            {(ItemID.BouncyGrenade, 1)},
            {(ItemID.Grenade, 2)},
            {(ItemID.BouncyGrenade, 2)},
            {(ItemID.Grenade, 4)},
            {(ItemID.BouncyGrenade, 4)},


            {(ItemID.SharkFin, 1)},
            {(ItemID.Coral, 1)},
            {(ItemID.SharkFin, 2)},
            {(ItemID.Coral, 2)},

            {(ItemID.BlackInk, 1)},
            {(ItemID.RedHusk, 1)},
            {(ItemID.OrangeBloodroot, 1)},
            {(ItemID.CyanHusk, 1)},
            {(ItemID.VioletHusk, 1)},
            {(ItemID.PurpleMucos, 1)},
            {(ItemID.YellowMarigold, 1)},
            {(ItemID.LimeKelp, 1)},
            {(ItemID.GreenMushroom, 1)},
            {(ItemID.TealMushroom, 1)},
            {(ItemID.SkyBlueFlower, 1)},
            {(ItemID.BlueBerries, 1)},
            {(ItemID.PinkPricklyPear, 1)},

            {(ItemID.BlackString, 1)},
            {(ItemID.BlueString, 1)},
            {(ItemID.BrownString, 1)},
            {(ItemID.CyanString, 1)},
            {(ItemID.GreenString, 1)},
            {(ItemID.LimeString, 1)},
            {(ItemID.OrangeString, 1)},
            {(ItemID.PinkString, 1)},
            {(ItemID.PurpleString, 1)},

            {(5350, 1)},

            {(ItemID.GoldBar, 10)},
            {(ItemID.GoldBar, 5)},

            {(ItemID.BloodMoonStarter, 1)},
            {(ItemID.GoblinBattleStandard, 1)},
            {(ModContent.ItemType<InsurgentCirclet>(), 1)},
            {(ModContent.ItemType<InsurgentBodyArmor>(), 1)},
            {(ModContent.ItemType<InsurgentFaulds>(), 1)},
            {(ItemID.GrapplingHook, 1)},
        };

        public bool BubbleNight = false;

        bool Check = false;
        public override void PostUpdateWorld()
        {
            if (!Main.dayTime)
            {
                if (!Check)
                {
                    BubbleNight = Main.rand.NextBool(9);

                    if (BubbleNight)
                    {
                        Main.NewText(Language.GetTextValue("Mods.Talid.Events.BubbleNight.Start"), Color.Teal);
                    }
                    Check = true;
                }
            }

            if (Main.dayTime)
            {
                if (Check)
                {
                    if (BubbleNight)
                    {
                        Main.NewText(Language.GetTextValue("Mods.Talid.Events.BubbleNight.End"), Color.Teal);
                        BubbleNight = false;
                    }

                    Check = false;
                }
            }

        }
    }

    public class PeacefulBubbleScene : ModSceneEffect
    {
        public override bool IsSceneEffectActive(Player player)
        {
            var sys = ModContent.GetInstance<PeacefulBubbleSystem>();
            return player.ZoneBeach && sys.BubbleNight;
        }

        public override int Music => MusicID.OtherworldlyJungle;

        public override SceneEffectPriority Priority => SceneEffectPriority.Event;
    }
}
