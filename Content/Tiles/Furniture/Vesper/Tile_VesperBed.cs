using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Talid.Content.Tiles.Furniture.Parent;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Talid.Content.Tiles.Furniture.Vesper
{
    public class Tile_VesperBed : BedTile
    {
        public override Color MapColor => Tile_VesperBrick.Map;
        public override int AssociatedItem => ModContent.ItemType<Item_VesperBed>();
        public override int AssociatedDust => ModContent.DustType<VesperDust>();
    }
}
