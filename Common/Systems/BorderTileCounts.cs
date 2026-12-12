using System;
using Talid.Common.BorderGeneration;
using Talid.Content.RiftBiome.RiftDesertResources;
using Talid.Content.RiftBiome.RiftSurfaceResources;
using Talid.Content.RiftBiome.RiftTundraResources;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Common.Systems
{
    public class BorderTileCounts : ModSystem
    {
        public int BlockCount;

        public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
        {
            BlockCount = tileCounts[BorderTerrainGeneration.TileType];
              
        }
    }
}
