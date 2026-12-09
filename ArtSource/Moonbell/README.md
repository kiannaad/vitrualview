# 月光铃花 v01

日期：2026-12-02。

## 文件

- Moonbell_v01.blend：可编辑母版、展示灯光、打包的设定参考及合并网格。
- Moonbell_v01.fbx：模型与 WindSway BlendShape；不包含运行时触碰逻辑。
- build_moonbell.py：生成源脚本。再次运行会替换 Moonbell_ / Presentation 命名集合；先另存手工修改。
- BeforeModeling.blend：建模前默认场景备份。
- Previews：Beauty、Front、Side 渲染。

## 使用

打开 blend 后，展示的是 Moonbell_GAME 集合。Moonbell_EDITABLE 保留独立花冠、叶片、花蕊、花茎和叶脉曲线，为避免重叠默认隐藏；编辑时关闭 GAME 集合，再开启 EDITABLE。

花冠为连续六瓣开放曲面并有薄壁，三朵花各自有弯曲花梗；叶片为弯曲网格及独立叶脉。颜色属于幻想风格。

帧 1–97 为形态键摆动示例，根部固定、位移随高度增加。FBX 不导出此动画时间线，只保留形态键，可由 Unity SkinnedMeshRenderer 设置权重。触碰后的弹簧回弹需另外编写运行逻辑。

## 验证及限制

- 合并网格：63,038 顶点、62,584 多边形；含根系总高约 0.978 米。大量细曲线导致面数仍高，暂作近景母版，未达到批量植被预算。
- 帧 25 的 WindSway 值为 0.85。
- FBX 回读：顶点数相同，Basis / WindSway 存在。
- Beauty / Front / Side 均由当前模型实际渲染。
- Blender PetalTint 颜色属性与节点材质不保证在 Unity 自动还原，尚未烘焙游戏纹理或重建 Unity 材质。
- 尚未完成 Unity 导入、键鼠交互、性能及碰撞验收。
- 概念图背面/三视图存在矛盾，本样板采用自洽的三花、六瓣结构，不作为严格测量复原。
