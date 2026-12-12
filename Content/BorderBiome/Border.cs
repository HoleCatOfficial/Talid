using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Talid.Common;
using Talid.Common.Systems;
using Talid.Content.Buffs;
using Talid.Content.Dusts;
using Talid.Content.RiftBiome;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.Capture;
using Terraria.ID;
using Terraria.ModLoader;

namespace Talid.Content.BorderBiome
{
    public class Border : ModBiome
    {
        public override CaptureBiome.TileColorStyle TileColorStyle => CaptureBiome.TileColorStyle.Crimson;

        public override int Music => MusicLoader.GetMusicSlot(Mod, "Assets/Music/BorderMusic");

        public override void OnInBiome(Player player)
        {
            Main.UseHeatDistortion = true;
        }
        public override string BestiaryIcon => "Talid/Assets/Textures/BorderIcon";
        public override string BackgroundPath => base.BackgroundPath;
        public override Color? BackgroundColor => base.BackgroundColor;
        public override string MapBackground => BackgroundPath;

        public override ModUndergroundBackgroundStyle UndergroundBackgroundStyle => ModContent.GetInstance<BorderBackgroundStyle>();

        public override bool IsBiomeActive(Player player)
        {
            bool b1 = ModContent.GetInstance<BorderTileCounts>().BlockCount > 100;

        
            return b1;
        }

        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh; 
        
    }
}
