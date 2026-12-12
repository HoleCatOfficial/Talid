using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace Talid.Common.DropRules
{
    //See also
    //Example Drop Condition: https://github.com/tModLoader/tModLoader/blob/1.4.4/ExampleMod/Common/ItemDropRules/DropConditions/ExampleDropCondition.cs
    //Example Journey Mode Drop Condition: https://github.com/tModLoader/tModLoader/blob/1.4.4/ExampleMod/Common/ItemDropRules/DropConditions/ExampleJourneyModeDropCondition.cs
    public class MasochistDropRuleCondition : IItemDropRuleCondition
    {
        public static LocalizedText Description;

        public MasochistDropRuleCondition()
        {
            Description ??= Language.GetOrRegister("Mods.Talid.DropConditions.MasochistMode");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return TalidMod.MasochistIsActive;
        }

        public bool CanShowItemDropInUI()
        {
            return TalidMod.MasochistIsActive;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
}

