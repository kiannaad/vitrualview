from pathlib import Path
import json,hashlib,zipfile,datetime
root=Path('E:/UnityProgram/VirtualView/ArtSource/WitchGarden')
rows=json.loads((root/'asset_manifest.json').read_text(encoding='utf-8'))
verified=json.loads((root/'verification.json').read_text(encoding='utf-8'))
names=['温室','星辉树','藤蔓桥','浮岛','月光铃花','金色星光百合','紫藤模块','魔法浇水壶','光镜机关','星灯笼','观景亭','望远镜','石作模块','小魔女向导']
details=['石砌底座、通行入口、拱形窗棂、双层穹顶、玫瑰窗、旗帜','扭转主干、裸露根系、三级树枝、独立五瓣花、金色光带、吊坠','独立桥板、下垂承梁、双股藤蔓扶手、立柱、旗帜','破碎锥形岩体、平面地表、独立铺石、压顶及垂藤','三朵六瓣薄壁花冠、花蕊、叶片与叶脉、根系、摆动形态键','六片回卷花瓣、花蕊、花苞、花茎与披针叶','枝条、卷须、三条渐细花序、独立蝶形花瓣与叶片','玻璃壶身、液面、金属笼架、月亮徽记、曲线把手、真实喷孔','阶梯祭坛、三组支架、独立旋转镜面、铆钉与聚光水晶','六角框架、窗格交叉花纹、星形封饰、灯芯、金属屋盖与提环','八角台基、立柱、车削栏杆、开放入口、玻璃穹顶、旗帜和吊灯','三脚架、套箍、支撑杆、分节镜筒、物镜与目镜、转轴和星坠','铺路石、围边、实心阶梯、界柱及顶饰','独立面部五官、分束头发、软尖帽、帽花、披肩披风、褶裙、手指、短靴与四翼']
table='\n'.join(f'| {i+1:02d} | {names[i]} | {r["triangles"]:,} | {details[i]} |' for i,r in enumerate(rows))
readme=f'''# 魔女花园 · 十四类三维资产

日期：2026-12-02。交付范围为本次拆解图的全部 14 类模型、可编辑 Blender 源文件、独立 FBX 及实际渲染。当前是风格化建模版本 v1，按概念图进行结构自洽的改编，不是工程测量复原。

## 直接打开

- `WitchGarden_Library.blend`：默认进入 `WitchGarden_Assembled` 三岛组合场景。
- 在 Blender 顶部场景菜单切换到 `WitchGardenLibrary`，展开对应 `WG_01` 至 `WG_14` 集合进行单资产编辑；默认仅显示温室，在 Outliner 开启其他集合即可查看。
- `Scene` 场景保留原月光铃花的分件母版；`Moonbell_EDITABLE` 与 `Moonbell_GAME` 分别为可编辑曲线/网格和合并变形副本。显示两份会重叠，应一次只开启一份。
- `Exports/`：14 个独立 FBX，以米为设计单位，按 Unity 常用 -Z Forward / Y Up 导出；曲线和修改器已求值为网格，源文件保留可编辑结构。
- `Previews/`：14 项各四张实际渲染，共 56 张；另外包含花园组合总览、两张第一人称高度渲染、全资产总览和四页多视角检查图。
- `asset_manifest.json`：网格数量、顶点、三角面和尺寸。`verification.json`：FBX 回读结果。

## 模型覆盖

下表统计的是导出 FBX 的三角面，不能把它当作实时批量摆放预算。

| 编号 | 模型 | 三角面 | 实际构成 |
| --- | --- | ---: | --- |
{table}

## 验证证据

14/14 个 FBX 均已实际重新导入 Blender：网格数量、顶点数、三角面数与导出清单一致，未发现非有限顶点。月光铃花保留 `Basis / WindSway`，三镜保留三个转轴 Empty，望远镜保留一个转轴 Empty。全部模型的正、侧、背及展示图已排版检查；修正了桥板被展示地面遮挡、阶梯支撑、稀疏树冠和温室玫瑰窗被屋顶遮挡等问题。

组合场景的第一人称图用于查看尺度和形体，不代表 Unity 键鼠通关或碰撞测试。

## 建模与运行时交付的边界

本次完成 14 类几何模型及展示材质。材质以 Blender 程序节点和颜色属性为主；尚未完成统一的游戏 UV、PBR 贴图烘焙、LOD、Unity Shader、碰撞体、角色骨骼蒙皮、角色动作及交互接入。花朵触碰回弹、发光切换、镜子旋转反馈均需在 Unity 接入；本次只保留几何与转轴/形态键条件。

其中巨树、紫藤、月光铃花保留了较高几何细节，适合继续制作低模和烘焙；直接大量实例化之前需要优化。树枝、根、服装等为可编辑独立部件，未宣称是用于变形的完整焊接拓扑。玻璃在 EEVEE 的当前展示效果偏磨砂，正式游戏材质需重新确认透明与折射。

没有改动现有 Unity `Assets` 内的原型脚本与场景。

## 修改和重建

手工精修前先另存 blend。`Scripts/build_*` 会重建对应的命名集合，不能直接覆盖手工修改。

需要从头重建时，先打开原始 `ArtSource/Moonbell/Moonbell_v01.blend`，再在 Blender 内按顺序运行 `build_props.py`、`build_architecture.py`、`build_botanical.py`、`build_guide.py`、`finish_library.py`、`assemble_garden.py`。原始参考 PNG 的本机路径保存在脚本中；已打包进 blend 的参考图可用于离线查看，换机器重跑需修改 REF 路径。

导出单项时进入库场景、开启对应集合；工具函数 `export_asset` 保留源结构，导出求值副本。`verify_exports.py` 实际回读全部 FBX，`make_contact.py` 将已有渲染排版（需要 Pillow），`package_delivery.py` 生成清单和 ZIP。

回滚：原月光铃花目录保留建模前备份；本轮仅增加 `ArtSource/WitchGarden`，不替换 Unity 原型。
'''
(root/'README.md').write_text(readme,encoding='utf-8')
doc=Path('D:/大肥鱼/Doc/变更/2026-12-02-魔女花园十四类建模.md')
doc.write_text(f'''# 魔女花园十四类资产建模

- 时间：2026-12-02（Asia/Shanghai）。
- 原因：用户要求完成拆解图中全部建模，扩展已完成的月光铃花。
- 改动：完成 14 类模型的 Blender 几何、展示材质、分件源结构、独立 FBX、三岛组合及多视角渲染，清单如下。
- 影响面：`E:/UnityProgram/VirtualView/ArtSource/WitchGarden`。原 Unity Assets、场景和脚本未改动。
- 验证证据：14/14 FBX 实际回读通过，网格数量/顶点数/三角面一致，无非有限顶点；月光铃花保留 WindSway，镜子与望远镜保留转轴。56 张单资产渲染已检查；花园组合和两张第一人称高度图已实际渲染。
- 限制：几何建模版本 v1。未完成统一游戏 UV、贴图烘焙、LOD、角色蒙皮动作和 Unity 集成/交互/碰撞/性能验收；高细节源资产不能直接视为低成本实时植被。程序材质不保证自动还原到 Unity。
- 回滚：保留原 Moonbell 源文件与建模前备份，本轮新增目录可独立归档；手工精修前另存，重跑生成脚本会重建对应集合。

| 编号 | 模型 | 导出三角面 | 构成 |
| --- | --- | ---: | --- |
{table}

[Blender 源文件](E:/UnityProgram/VirtualView/ArtSource/WitchGarden/WitchGarden_Library.blend) · [使用说明](E:/UnityProgram/VirtualView/ArtSource/WitchGarden/README.md) · [验证记录](E:/UnityProgram/VirtualView/ArtSource/WitchGarden/verification.json)

![实际组合渲染](E:/UnityProgram/VirtualView/ArtSource/WitchGarden/Previews/Garden_Assembled.png)
''',encoding='utf-8')
for p,link in [(Path('D:/大肥鱼/Doc/index.md'),'变更/2026-12-02-魔女花园十四类建模.md'),(Path('D:/大肥鱼/Doc/变更/index.md'),'2026-12-02-魔女花园十四类建模.md')]:
    text=p.read_text(encoding='utf-8-sig')
    if link not in text:p.write_text(text+f'\n- [魔女花园十四类建模]({link})（2026-12-02）：全套几何源资产、14个FBX回读、56张多视角与组合场景；游戏优化与Unity集成另行实施。\n',encoding='utf-8')
# Update the previous production workflow's factual status without claiming runtime delivery.
p=Path('D:/大肥鱼/Doc/设计/魔女花园从出图到三维资产交付流程.md')
s=p.read_text(encoding='utf-8-sig')
s=s.replace('概念图、14 类资产设定三视图、拆解总图与 Unity 简模已有产物；参考校准、精修模型、材质动画和正式交付仍是待执行方案。','概念图、14 类资产设定三视图、拆解总图、Unity 简模及 14 类 Blender 建模版本 v1 已有产物；游戏资产优化、材质动画与正式 Unity 交付尚未完成。')
s=s.replace('| Blender 精修资产 | 未制作 | 当前只有设计流程，不能作为已完成模型交付 |','| Blender 建模资产 | 14 类几何模型 v1 已制作 | 已输出源文件、14 个 FBX、56 张多视角；回读通过。游戏优化、烘焙、角色蒙皮与 Unity 集成未完成，见[建模记录](../变更/2026-12-02-魔女花园十四类建模.md) |')
p.write_text(s,encoding='utf-8')
assert verified['pass'] and len(verified['assets'])==14
assert len(list((root/'Exports').glob('*.fbx')))==14
for r in rows:
    for view in ['Beauty','Front','Side','Back']:assert (root/'Previews'/f"{r['asset']}_{view}.png").is_file()
files=[p for p in root.rglob('*') if p.is_file() and p.suffix not in ['.blend1','.blend2'] and p.name!='file_inventory.json']
inventory=[{'path':str(p.relative_to(root)).replace('\\','/'),'bytes':p.stat().st_size,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in sorted(files)]
(root/'file_inventory.json').write_text(json.dumps(inventory,ensure_ascii=False,indent=2),encoding='utf-8')
archive=root.parent/'WitchGarden_Models_20261202.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED,compresslevel=6) as z:
    for p in files+[root/'file_inventory.json']:z.write(p,'WitchGarden/'+str(p.relative_to(root)).replace('\\','/'))
with zipfile.ZipFile(archive) as z:
    assert z.testzip() is None
    n=len(z.namelist())
print(json.dumps({'assets':len(rows),'roundtrip_pass':verified['pass'],'single_asset_renders':56,'package_files':n,'zip_bytes':archive.stat().st_size,'archive':str(archive)},ensure_ascii=False))
