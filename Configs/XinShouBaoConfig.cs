using System.Collections.Generic;
using Terraria.ID;
using Terraria.ModLoader.Config;

namespace XinShouBao_Dawn.Configs
{
    //玩家自定义的新手包物品条目
    public class StarterPackItem
    {
        //物品选择器：点开后搜索选择任意原版/mod物品
        public ItemDefinition Item;

        [Range(1, 9999)]
        public int Stack = 1;
    }

    //游戏内 Mods 菜单 -> 新手包 -> 设置 里可自由增删改
    public class XinShouBaoConfig : ModConfig
    {
        //ServerSide = 配置存在服务器上，多人时以服务器配置为准并同步给客户端
        public override ConfigScope Mode => ConfigScope.ServerSide;

        //默认列表 = 之前的固定物品，玩家可在游戏里自行修改
        public List<StarterPackItem> StarterItems = new()
        {
            new StarterPackItem { Item = new ItemDefinition(ItemID.Wood), Stack = 9999 },
            new StarterPackItem { Item = new ItemDefinition(ItemID.Torch), Stack = 9999 },
            new StarterPackItem { Item = new ItemDefinition("ImproveGame", "StarburstWand"), Stack = 1 },
            new StarterPackItem { Item = new ItemDefinition("ImproveGame", "Autofisher"), Stack = 5 },
            new StarterPackItem { Item = new ItemDefinition("ImproveGame", "SpaceWand"), Stack = 1 },
            new StarterPackItem { Item = new ItemDefinition("ImproveGame", "CreateWand"), Stack = 1 },
            new StarterPackItem { Item = new ItemDefinition("ImproveGame", "Dummy"), Stack = 1 },
            new StarterPackItem { Item = new ItemDefinition("ImproveGame", "BannerChest"), Stack = 1 },
            new StarterPackItem { Item = new ItemDefinition("ImproveGame", "PotionBag"), Stack = 1 },
            new StarterPackItem { Item = new ItemDefinition("MagicStorage", "StorageHeart"), Stack = 1 },
            new StarterPackItem { Item = new ItemDefinition("MagicStorage", "CraftingAccess"), Stack = 1 },
            new StarterPackItem { Item = new ItemDefinition("MagicStorage", "StorageUnit"), Stack = 20 },
            new StarterPackItem { Item = new ItemDefinition("CalamityMod", "LaboratoryShelf"), Stack = 9999 },
        };
    }
}
