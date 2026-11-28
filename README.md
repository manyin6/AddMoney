# AddMoney

R.E.P.O. BepInEx 插件（GUID `yue.AddMoney` **1.1.1**）。房主/单机加局内货币（k$）。

## 操作

1. **F6** 开面板
2. 数字键改金额（单位 k$，默认 500 = 50 万）
3. **回车** 确认，Esc 关

HUD 刷新用 `CurrencyUI.instance.FetchCurrency()`。关面板会清 IMGUI 焦点，不解锁光标。

## 编译 / 安装

```
dotnet build D:\作业\AddMoney\AddMoney.csproj -c Release
```

拷 `bin\AddMoney.dll` 到 Steam 与 Gale「共享」的 `BepInEx\plugins\AddMoney\`。改 DLL 须完全退出 `REPO.exe`。
