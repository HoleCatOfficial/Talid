using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Talid.Content.Tiles.Furniture.Parent;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using static FargowiltasSouls.Core.Systems.DashManager;

namespace Talid.Content.Tiles.Furniture.Vesper
{
    public class Tile_VesperChest : ChestTile
    {
        public override Color MapColor => Tile_VesperBrick.Map;
        public override int AssociatedItem => ModContent.ItemType<Item_VesperChest>();
        public override int AssociatedDust => ModContent.DustType<VesperDust>();
        public override LocalizedText LockedText => this.GetLocalization("Locked");
        public override int KeyItem => ItemID.GoldenKey;
    }
}
