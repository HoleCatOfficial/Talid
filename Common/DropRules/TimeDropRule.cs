using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace Talid.Common.DropRules
{
    public class TimeDropRuleCondition : IItemDropRuleCondition
    {
        public static LocalizedText Description;
        public bool Day = false;

        public TimeDropRuleCondition(bool day)
        {
            Day = day;
            Description ??= Language.GetOrRegister("Mods.Talid.DropConditions.Time");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return Day ? Main.dayTime : !Main.dayTime;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
}
