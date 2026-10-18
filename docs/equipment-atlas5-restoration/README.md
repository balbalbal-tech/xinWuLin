# 原装备 UI_Item_5 图集恢复

本批只添加现有图标消费者已经引用的 `client/assets/ui/source/UI_Item_5_original.png`。PNG 是原资源的逐字节副本：6,058,660 字节，2048×2048 RGBA，SHA-256 `648d497f3f526e91039fbb8b1f67cd138f98f1495448fb1a74e03e5df0cac5b4`，Git blob `8b4455f4646175dc381bdcf6dbc39f2d64ee7687`。

来源为 `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72` 的 `Assets/Texture2D/UI_Item_5.png`。原项目已有该图；目标 `xinWuLin@c373619c8ec4c3d7a9e2dc6a7f815a698495452f` 的 `client/assets/ui/source` 完整95项目录没有目标文件，因此本批在重建项目中新增这个路径。没有重新绘制、裁剪、重编码原图，也没有替换已存在的武器图标映射。

## 已有消费链

`CombatTestItemIconCatalog.cs` 的以下三条原映射保持原样：

| 原图标 | 原sprite | x/y/宽/高 | 左/上/右/下留白 |
|---|---|---|---|
| 32808 护法罗汉之斗气手 | wea_han_014a0 | 1425/579/107/118 | 0/0/0/0 |
| 32802 秘毒刺客之隐秘针 | wea_dar_014a0 | 482/978/91/113 | 0/0/0/0 |
| 32872 蓝鲸皮甲 | man1_arm_013a0 | 457/1816/94/112 | 10/4/16/4 |

其中蓝鲸皮甲已有 mobile itemType `7595 → 32872` 的真实查询；另两条是已有 CombatTest 图标身份。本批没有将这两件物品新增到 mobile 库存、领取或装备准入域。

`CombatTestItemIcons.Get` 通过 `AssetFile.Read` 原始字节加载 PNG，再用已有 NGUI 左上角像素坐标构建 Godot `AtlasTexture`。该原图小于消费者现有8 MiB读限额。无需修改消费者、坐标、装备属性、背包或网络代码，也无需提交 Godot 生成的导入缓存。

## 来源与有限验证

`SOURCE_PINS.json` 锁定原PNG、五个 prefab/material/meta 源 blob、两级GUID及三条坐标。原 prefab 的 material GUID 为 `43083f898e8602a47a99d52ee12bef94`，material 的 texture GUID 为 `2ee6cda85bc23554d9447b2653fac493`，与原 `.meta` 逐项相符。

2026-10-17 实际运行 `tests/EquipmentAtlas5Resource/Check.py`：42项通过，自然退出0。包括PNG字节/SHA/Git blob、完整像素解码、全部3矩形边界、原留白、原GUID链与当前生产catalog一致；矩形内非透明像素分别4070、3355、8385。首轮同42项通过，但统计代码触发Pillow `getdata()` 弃用警告；仅检查脚本改为读取alpha字节后，第二轮42项通过且无该警告。生产资源字节未变。

可在完整项目根运行：

```sh
python3 tests/EquipmentAtlas5Resource/Check.py --root .
```

复核原五份文本源时可增加 `--source-evidence-dir <保存的原文本源目录>`；独立资源覆盖层可用 `--asset-root <overlay>` 对照完整项目的未改catalog。Pillow用于读取检查，不改图片。

本批无C#变更，没有新增SDK编译；上述结果是原资源与消费元数据检查，未运行Godot界面、未作游戏内视觉验收。
