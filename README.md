# 夜雀 Wiki Overlay

WPF + WebView2 实现的《东方夜雀食堂》Wiki 悬浮小窗，默认加载 `https://izakaya.cc/`。

## 预览

![夜雀 Wiki Overlay 使用截图](docs/screenshot-main.png)

## 下载

在 GitHub Releases 页面下载最新的 Windows 压缩包，解压后运行 `TouhouWikiOverlay.exe`。

## 运行

```powershell
dotnet run
```

也可以用 Visual Studio 打开 `TouhouWikiOverlay.csproj` 后直接启动调试。

## 快捷键

- `F8`: 显示 / 隐藏窗口
- `F10`: 循环调整透明度

## 使用建议

- 游戏建议使用无边框窗口化。
- 顶部导航按钮可快速打开稀客、普客、料理、酒水、食材、厨具、摆件、衣服、伙伴和货币页面。
- 查询、筛选等细节操作继续使用网页右上角菜单。
- 右侧工具条提供置顶、后退、刷新、首页和透明度调节。
- 如果第一次启动提示 WebView2 初始化失败，安装或修复 Microsoft Edge WebView2 Runtime。
