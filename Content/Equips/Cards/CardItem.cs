using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Talid.Content.Equips.Cards
{
    public abstract class CardItem : ModItem
    {
        public abstract string CardName { get; }

        /// <summary>
        /// All detail sprites are autoloaded and are fetched from the item texture with "_Detail" appended at the end.
        /// <br/> Detail sprites have two frames arranged vertically with 2 pixels padding. One for the front and one for the back.
        /// <para/> Typical dimensions for a card detail frame are <b>48 px x 72px</b>, three times the dimensions of the item sprite.
        /// </summary>
        public Asset<Texture2D> Detail { get; private set; }

        public override void SetStaticDefaults()
        {
            Detail = ModContent.Request<Texture2D>(Texture + "_Detail");
            DTUtils.RegisteredCards.Add(this, CardName);
        }

        public override bool ConsumeItem(Player player)
        {
            return false;
        }


        int clickCooldown = 0;
        public override bool CanRightClick()
        {
            return (Main.keyState.IsKeyDown(Keys.LeftShift) || Main.keyState.IsKeyDown(Keys.RightShift)) && clickCooldown <= 0;
        }

        public override void RightClick(Player player)
        {
            clickCooldown = 30;
            if (!CardUI.Visible)
            {
                ModContent.GetInstance<CardUISystem>().Open(this);
            }
        }

        public override void UpdateInventory(Player player)
        {
            Detail = ModContent.Request<Texture2D>(Texture + "_Detail");
            if (clickCooldown > 0)
            {
                clickCooldown--;
            }
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int index = tooltips.IndexOf(tooltips.First(n => n.Name == "ItemName")) + 1;

            TooltipLine UIInfo = new TooltipLine(Mod, "CardUIInfo", Language.GetTextValue("Mods.Talid.Extras.CardUIInfo"));

            if (index > 0 && index < tooltips.Count)
            {
                tooltips.Insert(index, UIInfo);
            }
        }

        public override bool PreDrawTooltipLine(DrawableTooltipLine line, ref int yOffset)
        {
            if (line.Name == "CardUIInfo")
            {
                Utils.DrawBorderStringFourWay(Main.spriteBatch, FontAssets.CombatText[0].Value, Language.GetTextValue("Mods.Talid.Extras.CardUIInfo"), line.X, line.Y + yOffset, Color.White with { A = 0 }, Color.DarkOrchid with { A = 0 }, new Vector2(0.5f, 0.5f), 1f);
                return false;
            }
            return true;
        }
    }
}
