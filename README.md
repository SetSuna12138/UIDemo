# 松果商店 · Unity UGUI 商店

像素风商店界面练习，包含商品列表、分类筛选、商品卡状态及购买确认窗。

## 运行演示

1. 使用 Git LFS 克隆仓库，在项目根目录运行 `git lfs pull`。
2. 用 Unity **6000.6.7f1** 打开项目，待依赖导入完毕。
3. 打开 [SampleScene.unity](Assets/Scenes/SampleScene.unity)，进入 Play Mode。

先将全部商品滚至末排，再切换「补给品」或「素材」。列表回到首行，分别显示 5 件与 4 件商品。切回「全部商品」后，点星露药剂价格即可查看确认窗，点「取消」返回。

## 主要资源

- [商品筛选](Assets/UI/Scripts/StoreCategoryFilter.cs) 按分类控制商品卡显隐并重置滚动位置。
- [商店预制体](Assets/UI/Prefabs/Store) 包含主面板、商品卡与购买确认窗模板。
- 当前版本以界面演示为主。星露药剂有确认窗示例数据，其他商品尚未完整绑定，数量调整与结算未完成。

[设计对照图](Assets/UI/01_Shop.png) 供比对布局。思源黑体许可见 [SIL Open Font License](SourceHanSans-LICENSE.txt)。
