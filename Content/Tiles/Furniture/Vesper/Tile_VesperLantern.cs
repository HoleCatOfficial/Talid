using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FullSerializer.Internal;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Talid.Content.Tiles.Furniture.Vesper
{
    public class Tile_VesperLantern : LanternTile
    {
        public override Color MapColor => Tile_VesperBrick.Map;
        public override int AssociatedItem => ModContent.ItemType<Item_VesperLantern>();
        public override int AssociatedDust => ModContent.DustType<VesperDust>();

        public override Color LightColor => new Color(70, 70, 50);
    }

}
