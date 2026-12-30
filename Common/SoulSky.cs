using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BreadLibrary.Core.Graphics.Spritebatch;
using BreadLibrary.Core.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib.Content.Helpers;
using Terraria;
using Terraria.ModLoader;

namespace Talid.Common
{
    public class SoulSky : ModSystem
    {
        public static SoulSky instance = ModContent.GetInstance<SoulSky>();
        public override void Load()
        {
            //On_Main.DrawTiles += On_Main_DrawTiles;

            On_Main.DoDraw_WallsAndBlacks += DrawBehindWallsHook;
        }

        public override void Unload()
        {
            
        }

        public bool FadeIn = false;
        public static bool DrawSky = false;

        public bool DoDraw = false;

        public override void PostUpdateNPCs()
        {
            if (!Monolith)
            {
                if (TalidMod.EternityIsActive && !FadeIn)
                {
                    DrawSky = Main.npc.Any(n => n.ModNPC is WyvernCorpseHead head && n.active);
                }
            }
            
        }

        public static bool Monolith = false;

        public Color ScrollBackColor = ColorLib.Soul;

        public float FlashOpacity = 0f;
        float ScrollX = 0f;
        float ScrollY = 0f;

        private void DrawBehindWallsHook(On_Main.orig_DoDraw_WallsAndBlacks orig, Main self)
        {
            if (Main.dedServ)
            {
                orig(self);
                return;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;

            if (DrawSky || Monolith)
            {

                ScrollX += 3f;
                ScrollY += 1.5f;

                float GlobalOpacity = DTConfig.instance.PhotosensitivityMode ? 0.3f : 1f;



                var Cap = spriteBatch.Capture();

                spriteBatch.End();

                Cap.SamplerState = SamplerState.PointWrap;

                spriteBatch.Begin(Cap);

                Vector2 Position = Main.screenPosition;

                Main.EntitySpriteDraw(DTAssetLib.Square.Value, Position - Main.screenPosition, new Rectangle((int)(ScrollX * 1.1f), (int)(ScrollY * 1.1f), Main.screenWidth, Main.screenHeight), (ColorLib.Soul3.Darken(0.7f)) * GlobalOpacity, 0f, DTAssetLib.TilableNoise(3).Value.Size() / 2, 40f, SpriteEffects.None, 0f);

                //Why do you use noise 3 for noise 10's drawing?
                //I don't know, but doing it any other way causes it to not fit properly on the screen without needing to scale up the texture further, and I like the scale it's at.
                Main.EntitySpriteDraw(DTAssetLib.TilableNoise(10).Value, Position - Main.screenPosition, new Rectangle((int)ScrollX, (int)ScrollY, Main.screenWidth, Main.screenHeight), (ColorLib.Soul3 with { A = 0 } * 0.5f) * GlobalOpacity, 0f, DTAssetLib.TilableNoise(3).Value.Size() / 2, 6f, SpriteEffects.None, 0f);
                Main.EntitySpriteDraw(DTAssetLib.TilableNoise(10).Value, Position - Main.screenPosition, new Rectangle((int)(ScrollX * 1.2f), (int)(ScrollY * 1.2f), Main.screenWidth, Main.screenHeight), (ScrollBackColor with { A = 0 } * 0.35f) * GlobalOpacity, 0f, DTAssetLib.TilableNoise(3).Value.Size() / 2, 6f, SpriteEffects.None, 0f);
                Main.EntitySpriteDraw(DTAssetLib.TilableNoise(10).Value, Position - Main.screenPosition, new Rectangle((int)(ScrollX * 1.1f), (int)(ScrollY * 1.1f), Main.screenWidth, Main.screenHeight), (Color.White with { A = 0 } * 0.75f) * GlobalOpacity, 0f, DTAssetLib.TilableNoise(3).Value.Size() / 2, 6f, SpriteEffects.None, 0f);

                Main.EntitySpriteDraw(DTAssetLib.Vingette2.Value, (Position + (Main.ScreenSize.ToVector2() * 0.5f)) - Main.screenPosition, null, Color.White with { A = 0 } * GlobalOpacity, 0f, DTAssetLib.Vingette2.Value.Size() / 2, 1.6f, SpriteEffects.None, 0f);


                if (!DTConfig.instance.PhotosensitivityMode)
                {
                    Main.EntitySpriteDraw(DTAssetLib.Square.Value, (Position + (Main.ScreenSize.ToVector2() * 0.5f)) - Main.screenPosition, null, Color.White with { A = 0 } * FlashOpacity, 0f, DTAssetLib.Square.Value.Size() / 2, 4000f, SpriteEffects.None, 0f);
                }

                spriteBatch.ResetToDefault();
            }

            orig(self);
        }



        public static void Activate()
        {
            SoulSky.instance.FadeIn = true;
        }
        public override void PostUpdateTime()
        {
            if (FadeIn)
            {
                if (FlashOpacity < 1f)
                {
                    FlashOpacity += 0.1f;
                }
                else
                {
                    DrawSky = true;
                    FadeIn = false;
                }
            }
            else
            {
                if (DrawSky)
                {
                    if (FlashOpacity > 0f)
                    {
                        FlashOpacity -= 0.05f;
                    }
                }
                else
                {

                }
            }
        }
    }
}
