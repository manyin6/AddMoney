# AddMoney

R.E.P.O. BepInEx 插件（GUID `yue.AddMoney` **1.1.1**）。给房主 / 单机加局内货币（k$）。

[![Version](https://img.shields.io/badge/version-1.1.1-blue)](https://github.com/manyin6/AddMoney/releases)
[![Game](https://img.shields.io/badge/R.E.P.O.-v0.5.1-orange)](https://store.steampowered.com/app/3241660/REPO/)
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](LICENSE)

## 下载

从 [Releases](https://github.com/manyin6/AddMoney/releases/latest) 下载 `AddMoney-1.1.1.zip`，把 DLL 放到：

```
BepInEx/plugins/AddMoney/
```

改 DLL 后须**完全退出** `REPO.exe` 再拷贝、再启动。

## 操作

1. **F6** 开面板
2. 数字键改金额（单位 k$，默认 500 = 50 万）
3. **回车** 确认，Esc 关

HUD 刷新用 `CurrencyUI.instance.FetchCurrency()`。关面板会清 IMGUI 焦点，不解锁光标。仅房主 / 单机有效。

## 构建

```bash
dotnet build AddMoney.csproj -c Release
```

自定义游戏目录：

```bash
dotnet build -c Release -p:GameDir="E:\\SteamLibrary\\steamapps\\common\\REPO"
```

本机没有游戏目录时，会改用 NuGet 参考库（BepInEx 源 + `R.E.P.O.GameLibs.Steam` 0.4.4-ngd.0）。公开参考库目前最新为 0.4.4，与目标游戏 v0.5.1 可能不完全一致。

输出：`bin/AddMoney.dll`。

## 许可证

MIT License
