# 星露庭院 · 魔女浮空植物园简模

场景：Assets/WitchGarden/Scenes/StardewGarden.unity。
Unity：2022.3.62f3，Built-in 渲染管线。

打开场景并点击 Play。WASD 移动，鼠标观察，Shift 加速，E 交互，Esc 释放鼠标；单击游戏窗口重新捕获鼠标。

三个区域：入口月光花圃（日光水碗触发花开）、日光温室（光镜按 E 三次生长桥梁）、星辉树庭（祭坛水晶点亮树庭）。桥未生长时保留连续踏石，便于自由查看简模。进度 0/3 到 3/3，重复触发不重复计数。

模型使用 Unity 基础网格，层级中的花圃、温室、树庭可分别编辑。Witch Garden/Create Prototype Scene 会重新生成本原型；生成前会提示保存有改动的当前场景。普通调整建议直接编辑现有场景。截图生成菜单：Witch Garden/Capture Preview。

验证：脚本编译后 Console error 为 0；Play 模式验证三个交互反馈、重复触发计数、控制器五段路线；射线可正确命中水碗、光镜、水晶。未进行完整人工键鼠通关，尚无正式美术、音效或谜题设计。

Unity MCP：com.coplaydev.unity-mcp 10.1.0，锁定 FPSResearch 使用的提交 c14de1e6dc01ab42d2bb358730cff954bce0ce6b；本机 HTTP 服务已连接。包配置原始备份在 UserSettings/WitchGardenBackup-20261130。

回滚：移除本次新增的 Assets/WitchGarden 及其 .meta；如需移除 MCP，用备份恢复 Packages/manifest.json 和 packages-lock.json。默认 SampleScene 未覆盖。

中文标牌使用本机 Windows 黑体，仅用于当前本机原型预览；对外分发时请替换为具有相应分发许可的字体。
