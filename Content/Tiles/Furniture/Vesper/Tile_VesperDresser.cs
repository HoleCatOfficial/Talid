using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Talid.Content.Tiles.Furniture.Parent;
using Terraria.ModLoader;

namespace Talid.Content.Tiles.Furniture.Vesper
{
    public class Tile_VesperDresser : DresserTile
    {
        public override Color MapColor => Tile_VesperBrick.Map;
        public override int AssociatedItem => ModContent.ItemType<Item_VesperChest>();
        public override int AssociatedDust => ModContent.DustType<VesperDust>();
    }
}
