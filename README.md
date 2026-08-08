# 新手包 (XinShouBao_Dawn)

一个自用的 Terraria tModLoader 模组：新角色开局自动获得一个「新手包」，右键打开即可获得一系列初始物资。**物资列表可以在游戏内自由配置，无需修改代码。**

## 功能

- 新角色创建时自动获得 1 个新手包
- 右键新手包消耗 1 个，给予配置列表中的所有物品
- **物品列表完全可配置**：Mods 菜单 → 新手包 → 设置
  - 点 `+` 号添加物品（支持原版和任意模组的物品）
  - 每行可修改数量（1 ~ 9999）
  - 可删除任意条目
  - 配置自动保存为 JSON 文件
- **多人模式以服务器配置为准**：配置为 ServerSide，房主（服务器）修改后自动同步给所有客户端，非房主玩家的配置界面为只读
- 列表中的物品所属模组未安装时，该条目自动跳过，不会报错

## 合成

- 100 个木头 → 1 个新手包

## 默认物品列表

首次加载时默认包含以下物品（可在游戏内自行增删改）：

| 来源 | 物品 | 数量 |
|---|---|---|
| 原版 | 木头 | 9999 |
| 原版 | 火把 | 9999 |
| 更好的体验 (ImproveGame) | 星爆法杖 | 1 |
| 更好的体验 (ImproveGame) | 钓鱼机 | 5 |
| 更好的体验 (ImproveGame) | 空间法杖 | 1 |
| 更好的体验 (ImproveGame) | 建造法杖 | 1 |
| 更好的体验 (ImproveGame) | 大草人 | 1 |
| 更好的体验 (ImproveGame) | 旗帜盒 | 1 |
| 更好的体验 (ImproveGame) | 药水袋 | 1 |
| 魔法储存 (MagicStorage) | 储存核心 | 1 |
| 魔法储存 (MagicStorage) | 制作核心 | 1 |
| 魔法储存 (MagicStorage) | 储存单元 | 20 |
| 灾厄 (CalamityMod) | 实验室架 | 9999 |

## 配置存储位置

- 单机：`Documents/My Games/Terraria/tModLoader/ModConfigs/XinShouBao_Dawn.json`
- 联机：存储在服务器（房主）机器上的上述路径

## 安装（玩家）

> 暂未发布 Release，可先自行构建，或等仓库发布 `.tmod` 文件。

1. 将 `.tmod` 文件放入 `Documents/My Games/Terraria/tModLoader/Mods/` 目录
2. 在 tModLoader 的 Mods 菜单中启用

## 构建（开发者）

1. 将本仓库放入 `Documents/My Games/Terraria/tModLoader/ModSources/XinShouBao_Dawn/`
2. 在 tModLoader 的 Mods 菜单中点击「重新加载」即可构建
3. 或在项目目录执行 `dotnet build`

## 本地化

- 简体中文（zh-Hans）
- 英文（en-US）
