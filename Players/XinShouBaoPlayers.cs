using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace XinShouBao_Dawn.Players
{
    public class XinSHouBaoPlayers : ModPlayer
    {
        public override IEnumerable<Item> AddStartingItems(bool mediumCoreDeath)
        {
            yield return new Item(ModContent.ItemType<Items.XinShouBao>());
        }
    }
}
