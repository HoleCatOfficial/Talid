using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Talid.Content.Tiles.Furniture.Vesper;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using static FargowiltasSouls.Core.Systems.DashManager;

namespace Talid.Content.Tiles.Furniture.Parent
{
    public abstract class CandelabraTile : ModTile
    {
        public abstract Color MapColor { get; }
        public abstract Color LightColor { get; }
        public virtual float LightMultiplier => 0.02f;

        public abstract int AssociatedItem { get; }
        public abstract int AssociatedDust { get; }

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileLighted[Type] = true;

            AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTorch);

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
            TileObjectData.newTile.Origin = new Point16(1, 0);
            TileObjectData.newTile.CoordinateHeights = [16, 18];
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.Platform | AnchorType.Table, 1, 1);
            TileObjectData.newTile.LavaDeath = true;
            TileObjectData.addTile(Type);

            AddMapEntry(MapColor, Language.GetText("MapObject.Candelabra"));
            DustType = AssociatedDust;

            RegisterItemDrop(AssociatedItem);
        }

        public override void HitWire(int i, int j)
        {
            Tile tile = Main.tile[i, j];
            int topX = i - tile.TileFrameX % 32 / 16;
            int topY = j - tile.TileFrameY % 32 / 16;

            short frameAdjustment = (short)(tile.TileFrameY >= 34 ? -34 : 34);

            for (int x = topX; x < topX + 2; x++)
            {
                for (int y = topY; y < topY + 2; y++)
                {
                    Main.tile[x, y].TileFrameY += frameAdjustment;
                    Wiring.SkipWire(x, y);
                }
            }

            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                NetMessage.SendTileSquare(-1, topX, topY, 3, 2);
            }
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            if (Main.tile[i, j].TileFrameY / 32 != 0)
            {
                return;
            }

            r = LightColor.R * LightMultiplier;
            g = LightColor.G * LightMultiplier;
            b = LightColor.B * LightMultiplier;
        }
    }
}
