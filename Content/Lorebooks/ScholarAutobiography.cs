using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Talid.Content.Lorebooks
{
    public class ScholarAutobiography : BaseLoreBook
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
                Language.GetText("Mods.Talid.BookText.ScholarAutobiography.Page1").Value,
                Language.GetText("Mods.Talid.BookText.ScholarAutobiography.Page2").Value,
                Language.GetText("Mods.Talid.BookText.ScholarAutobiography.Page3").Value,
                Language.GetText("Mods.Talid.BookText.ScholarAutobiography.Page4").Value,
            };

            ModContent.GetInstance<TextReaderSystem>().OpenLocalizedBook("ScholarAutobiography", 2000, pages.Count);
            return true;
        }

    }
}
