using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using XinShouBao_Dawn.Configs;

namespace XinShouBao_Dawn.Items
{
    public class XinShouBao : ModItem
    {
        //静态属性
        public override void SetStaticDefaults()
        {
            //旅行模式研究数量
            Item.ResearchUnlockCount = 1;
        }

        //基础属性
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = 999;
            Item.rare = ItemRarityID.Blue;
            Item.consumable = true;
        }

        //合成表
        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();

            recipe.AddIngredient(ItemID.Wood, 100);

            recipe.Register();
        }

        //右键开启
        public override bool CanRightClick()
        {
            return true;
        }

        //开启后逻辑
        public override void RightClick(Player player)
        {
            var source = player.GetSource_OpenItem(Type);
            var config = ModContent.GetInstance<XinShouBaoConfig>();

            //给予配置列表里的所有物品
            foreach (var entry in config.StarterItems)
            {
                if (entry?.Item == null || entry.Item.IsUnloaded || entry.Stack <= 0)
                {
                    continue;
                }

                player.QuickSpawnItem(source, entry.Item.Type, entry.Stack);
            }
        }
    }
}
