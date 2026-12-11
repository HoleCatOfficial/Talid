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
using Terraria.ObjectData;

namespace Talid.Content.Tiles.Furniture.Vesper
{
    public class Tile_DreamstoneColumn : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSpelunker[Type] = true;
            TileID.Sets.ChecksForMerge[Type] = true;
            TileID.Sets.BlockMergesWithMergeAllBlock[Type] = true;
            TileID.Sets.BlockMergesWithMergeAllBlockOverride[Type] = true;
            Main.tileBlendAll[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileBlockLight[Type] = true;
            TileID.Sets.IsBeam[Type] = true;
            
           

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(39, 37, 36), name);

            DustType = ModContent.DustType<DreamstoneDust>();

            HitSound = SoundID.Tink;
            MineResist = 1f;
            MinPick = 6;
        }
    }
}
