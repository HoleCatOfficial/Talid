using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace Talid.Content.Equips.Cards
{
    public class CardUISystem : ModSystem
    {
        internal CardUI cUI;
        private UserInterface pInterface;

        public override void Load()
        {
            if (!Main.dedServ)
            {
                cUI = new CardUI();
                cUI.Activate();
                pInterface = new UserInterface();
                pInterface.SetState(cUI);
            }
        }

        public void Open(CardItem card)
        {
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.MenuOpen);
                pInterface?.SetState(cUI);
                cUI.currentCard = card;
                CardUI.Visible = true;
                
            }
        }

        public void Close()
        {
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.MenuClose);
                pInterface?.SetState(null);
                CardUI.Visible = false;
            }
        }
        public override void UpdateUI(GameTime gameTime)
        {
            if (!Main.dedServ)
            {
               
                if (CardUI.Visible)
                {
                    Main.LocalPlayer.mouseInterface = true;
                    pInterface?.Update(gameTime);

                    if (Main.LocalPlayer.controlInv)
                    {
                        Close();
                    }
                }
            }
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int inventoryIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Inventory"));
            if (inventoryIndex != -1 && CardUI.Visible)
            {
                layers.Insert(inventoryIndex, new LegacyGameInterfaceLayer(
                    "Talid: Card UI",
                    () => { pInterface.Draw(Main.spriteBatch, new GameTime()); return true; },
                    InterfaceScaleType.UI)
                );
            }
        }
    }
}
