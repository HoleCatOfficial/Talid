using Terraria;
using Terraria.ModLoader;

namespace Talid.Content.Buffs
{

    public class ShadeHeartPetBuff : ModBuff
    {

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
            //Main.vanityPet[Type] = true;
            //Main.lightPet[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            bool unused = false;
            player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref unused, ModContent.ProjectileType<ShadeHeartPet>());
        }
    }
}