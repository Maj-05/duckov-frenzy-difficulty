# Duckov 狂暴 / 自定义难度解锁（Frenzy Difficulty Unlock）

《逃离鸭科夫》(Escape from Duckov) 的难度解锁模组，Steam 创意工坊 [3599782212](https://steamcommunity.com/sharedfiles/filedetails/?id=3599782212) 的源码归档。

> 功能：让**已有存档**切换到自定义的「狂暴」难度，不必重开新档。模组可能在设置难度时消耗较多资源，设好后可关闭模组，需要时再打开。
>
> 推荐搭配难度本体模组：[3595830518 三角洲行动机密/绝密难度](https://steamcommunity.com/sharedfiles/filedetails/?id=3595830518)。

## 源码说明（重要）

工坊版 `3599782212` 的**原始 C# 源码未单独保存**，工作区中能找到的是作者的**难度模组重写版源码** `DeltaForceDifficulty/src/`（9 个文件，约 44 KB）。两者功能相关（都是难度系统），但**并非逐行对应**：重写版采用游戏 3.0.20 内置的 `Duckov.Rules.Ruleset` 数据驱动方案，不再依赖 BepInEx，而工坊版是早期实现。

`src/` 目录内容：

| 文件 | 作用 |
|---|---|
| `Plugin.cs` | ModBehaviour 入口、生命周期、事件 |
| `ModConfig.cs` | INI 配置读写 |
| `DifficultyPreset.cs` | 难度预设表（普通 / 机密 / 绝密 / 终夜 / 自定义） |
| `RulesetBridge.cs` | 反射写入 `Duckov.Rules.Ruleset` |
| `LootBridge.cs` | 反射写入 `LevelConfig` 爆率 |
| `HiddenScore.cs` | 隐藏分（撤离 / 阵亡增减） |
| `MenuWindow.cs` | 游戏内 F8 菜单 |
| `InputCompat.cs` | 新旧 Input System 兼容 |
| `Core.cs` | 日志、本地化 |

如果你要的是**工坊原版的精确源码**，这里没有；这份是同一作者的后续重写实现，可作为参考或替代品。

## 构建

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
# 安装到游戏：追加 -Install
```

适配环境：游戏原生 Mod 加载器（`Duckov.Modding.ModManager`），与创意工坊 Mod 同一种格式。

## 许可

MIT。游戏本体、Unity 及 TeamSoda 程序集版权归各自所有者。
