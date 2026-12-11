using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Talid.Content.Tiles.Furniture.Parent;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Talid.Content.Tiles.Furniture.Vesper
{
    public class Tile_VesperPlatform : PlatformTile
    {
        public override Color MapColor => Tile_VesperBrick.Map;

        public override int AssociatedDust => ModContent.DustType<VesperDust>();
    }
}
