using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Talid.Content.Tiles.Furniture.Vesper
{

    public class Tile_VesperBrick : ModTile
    {
        public static Color Map = new Color(144, 124, 102);
        public override void SetStaticDefaults()
        {
            Main.tileSpelunker[Type] = true;
            TileID.Sets.ChecksForMerge[Type] = true;
            TileID.Sets.BlockMergesWithMergeAllBlock[Type] = true;
            TileID.Sets.BlockMergesWithMergeAllBlockOverride[Type] = true;
            Main.tileBlendAll[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(173, 148, 120), name);

            DustType = ModContent.DustType<VesperDust>();

            HitSound = SoundID.Tink;
            MineResist = 1f;
            MinPick = 6;
        }
    }
}
