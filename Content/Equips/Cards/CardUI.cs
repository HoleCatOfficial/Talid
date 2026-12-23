using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BreadLibrary.Core.Graphics.Spritebatch;
using BreadLibrary.Core.Utilities;
using Fargowiltas.Content.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Default;
using Terraria.UI;

namespace Talid.Content.Equips.Cards
{
    public class CardUI : UIState
    {
        private UIPanel panel;

        public static bool Visible = false;
        public CardItem currentCard = null;

        //0 = front, 1 = back
        public int currentSide = 0;
        public override void OnInitialize()
        {
            if (Main.dedServ)
                return;

            panel = new UIPanel();
            panel.HAlign = 0.5f;
            panel.VAlign = 0.5f;
            panel.Width.Set(50f * Main.UIScale, 0f);
            panel.Height.Set(74f * Main.UIScale, 0f);
            panel.BackgroundColor = Color.Transparent;
            panel.BorderColor = Color.Transparent;


            Append(panel);
        }

        public override void OnActivate()
        {
            Entry = true;
        }

        public override void LeftClick(UIMouseEvent evt)
        {
            if ((Main.keyState.IsKeyDown(Keys.LeftShift) || Main.keyState.IsKeyDown(Keys.RightShift)))
            {
                ModContent.GetInstance<CardUISystem>().Close();
            }
            else
            {
                FlipCard();
            }
        }

        public int flipTime = 0;
        public bool flipping = false;
        public void FlipCard()
        {
            if (!Entry)
            {
                if (!flipping)
                {
                    if (currentSide == 0)
                    {
                        currentSide = 1;
                    }
                    else
                    {
                        currentSide = 0;
                    }
                    SoundEngine.PlaySound(new SoundStyle(DTAssetLib.AudioPath + "/CardFlip") with { MaxInstances = 0, PitchVariance = 0.5f, Volume = 2f });
                    flipping = true;
                }
            }
         
        }

        public override void ScrollWheel(UIScrollWheelEvent evt)
        {
            if (!Entry)
            {
                CardZoom = evt.ScrollWheelValue;

                CardZoom = MathHelper.Clamp(CardZoom, 0f, 10f);
            }
        }

        bool Entry = false;
        int EntryTime = 0;

        float CardZoom = 0f;

        int OldWidthTime = 0;
        float OldWidthProgress = 0f;
        float OldWidth = 0;

        int NewWidthTime = 0;
        float NewWidthProgress = 0f;
        float NewWidth = 0f;
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (Entry)
            {
                EntryTime++;

                if (EntryTime > 15)
                {
                    Entry = false;
                }

                Rectangle Side = new Rectangle(0, 74 * currentSide, 48, 72);

                float Scale = MathHelper.Lerp(0.1f, 1f, (float)EntryTime / 15f);
                Vector2 Position = Vector2.Lerp(panel.GetDimensions().Center() + new Vector2(0, 1000), panel.GetDimensions().Center() + new Vector2(0, 100), (float)EntryTime / 15f);

                float Opacity = MathHelper.Lerp(0f, 0.6f, (float)EntryTime / 15f);
                spriteBatch.Draw(DTAssetLib.Circle.Value, panel.GetDimensions().Center(), null, Color.Black * Opacity, 0f, DTAssetLib.Circle.Size() / 2, 90, SpriteEffects.None, 0f);

                if (currentCard != null && currentCard.Detail != null)
                {

                    spriteBatch.Draw(currentCard.Detail.Value, Position, Side, Color.White, 0f, Side.Size() / 2, Main.UIScale * (2f) * Scale, SpriteEffects.None, 0f);
                }
            }
            else
            {
                EntryTime = 0;

                if (flipping)
                {
                    flipTime++;

                    if (flipTime < 5f)
                    {
                        OldWidthTime++;
                        OldWidthProgress = (float)OldWidthTime / 5f;
                    }
                    else
                    {
                        NewWidthTime++;
                        NewWidthProgress = (float)NewWidthTime / 5f;
                    }

                    if (flipTime > 10)
                    {
                        OldWidthTime = 0;
                        NewWidthTime = 0;
                        flipTime = 0;
                        flipping = false;
                    }
                }

                float flipProgress = (float)flipTime / 10f;

                if (flipProgress < 0.5f)
                {
                    OldWidth = MathHelper.Lerp(0.8f, 0f, OldWidthProgress);
                    NewWidth = 0f;
                }
                else
                {
                    OldWidth = 0f;
                    NewWidth = MathHelper.Lerp(0f, 0.8f, NewWidthProgress);
                }

                Rectangle Old = new Rectangle(0, 74 * (currentSide == 0 ? 1 : 0), 48, 72);
                Rectangle Side = new Rectangle(0, 74 * currentSide, 48, 72);


                if (currentCard != null && currentCard.Detail != null)
                {
                    var cap = spriteBatch.Capture();

                    spriteBatch.End();

                    cap.SamplerState = SamplerState.PointClamp;

                    spriteBatch.Begin(cap);

                    spriteBatch.Draw(DTAssetLib.Circle.Value, panel.GetDimensions().Center(), null, Color.Black * 0.6f, 0f, DTAssetLib.Circle.Size() / 2, 90, SpriteEffects.None, 0f);

                    if (!flipping)
                    {
                        spriteBatch.Draw(currentCard.Detail.Value, panel.GetDimensions().Center(), Side, Color.White, 0f, Side.Size() / 2, Main.UIScale * (2f + CardZoom), SpriteEffects.None, 0f);
                    }
                    else
                    {
                        if (flipProgress < 0.5f)
                        {
                            spriteBatch.Draw(currentCard.Detail.Value, panel.GetDimensions().Center(), Old, Color.White, 0f, Side.Size() / 2, new Vector2(OldWidth, 1f) * (Main.UIScale * (2f + CardZoom)), SpriteEffects.None, 0f);
                        }
                        else
                        {
                            spriteBatch.Draw(currentCard.Detail.Value, panel.GetDimensions().Center(), Side, Color.White, 0f, Side.Size() / 2, new Vector2(NewWidth, 1f) * (Main.UIScale * (2f + CardZoom)), SpriteEffects.None, 0f);
                        }
                    }

                    Utils.DrawBorderString(spriteBatch, "Click to flip the card!", panel.GetDimensions().Center() + new Vector2(0, (100 + (40 * CardZoom)) * Main.UIScale), Color.Green, 1.4f * Main.UIScale, 0.5f, 0.5f);
                    Utils.DrawBorderString(spriteBatch, "Shift Click to close.", panel.GetDimensions().Center() + new Vector2(0, (130 + (40 * CardZoom)) * Main.UIScale), Color.DarkGreen, 1.2f * Main.UIScale, 0.5f, 0.5f);

                    spriteBatch.ResetToDefaultUI();
                }
            }
        }
    }
}
