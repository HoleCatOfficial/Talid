using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Talid.Content.Lorebooks
{
    public class HekateBook3 : BaseLoreBook
    {

        public override void SetDefaults()
        {
            base.SetDefaults();
        }

        public override bool? UseItem(Player player)
        {
            if (PageReader.Visible)
                return true;

            var pages = new List<string>()
            {
                Language.GetText("Mods.Talid.BookText.HekateBook3.Page1").Value,
                Language.GetText("Mods.Talid.BookText.HekateBook3.Page2").Value,
                Language.GetText("Mods.Talid.BookText.HekateBook3.Page3").Value
            };

            ModContent.GetInstance<TextReaderSystem>().OpenLocalizedBook("HekateBook3", 2000, pages.Count);
            return true;
        }
    }
}
