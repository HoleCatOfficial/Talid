using Terraria;
using Terraria.ID;
using Terraria.ModLoader;


namespace Talid.Content.Equips
{
    // The AutoloadEquip attribute automatically attaches an equip texture to this item.
    // Providing the EquipType.Head value here will result in TML expecting a X_Head.png file to be placed next to the item's main texture.
    [AutoloadEquip(EquipType.Head)]
    public class InsurgentCirclet : ModItem
    {


        public override void SetStaticDefaults()
        {
            ArmorIDs.Head.Sets.DrawFullHair[Item.headSlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 16;
            Item.value = Item.sellPrice(gold: 8);
            Item.rare = ModContent.RarityType<PearlRarity>(); 
            Item.defense = 2;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<InsurgentBodyArmor>() && legs.type == ModContent.ItemType<InsurgentFaulds>();
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.1f;
        }

        public override void UpdateArmorSet(Player player)
        {
            player.DefaultSetBonusText(Item);
            player.GetDamage(ModContent.GetInstance<ScepterClass>()) *= 1.10f;
            player.ScepterClass().Range += 2;
            if (player.TryGetModPlayer<InsurgentPlayer>(out var t))
            {
                t.Active = true;
            }
        }
    }

    public class InsurgentPlayer : ModPlayer
    {
        public bool Active = false;
        public int WispCount = 0;
        public int DamageBooster = 0;
        public int WispCounter = 0;

        public override void ResetEffects()
        {
            Active = false;
        }

        public override void PostUpdateEquips()
        {
            if (Active)
            {
                if (Player.velocity.Length() > 5)
                {
                    WispCounter++;

                    if (WispCount == 0 && DamageBooster != 0)
                    {
                        DamageBooster = 0;
                    }

                    if (WispCounter % 240 == 0 && WispCount < 10)
                    {
                        Projectile.NewProjectile(Player.GetSource_Misc("InsurgentSoulSpawn"), Player.Center + Main.rand.NextVector2Circular(300, 300), Main.rand.NextVector2Circular(3, 3), ModContent.ProjectileType<InsurgentSpirit>(), 0, 0, Player.whoAmI);
                        WispCount++;
                        DamageBooster++;
                    }
                }

                if (TalidMod.ArmorSetBonusHotKey.JustPressed)
                {
                    foreach (Projectile proj in Main.projectile)
                    {
                        if (proj.active && proj.owner == Player.whoAmI && proj.type == ModContent.ProjectileType<InsurgentSpirit>())
                        {
                            proj.ai[0] = 1;
                        }
                    }
                    WispCount = 0;
                }
            }
        }


    }
}