# 强化等待时间修复 · InstantPerkTimeFix

《逃离鸭科夫》独立 Mod，将原版 Perk 强化流程中超过 1 秒的等待临时缩短为 1 秒。
保留材料、金钱、等级和前置条件，仍需按游戏原流程确认完成。

**仅依赖 Harmony，不依赖 Instant Building Upgrade。**

## 安装

1. 订阅并启用 Harmony（工坊 ID：3589088839）。
2. 从 Releases 下载压缩包，将其中的 InstantPerkTimeFix 文件夹解压到游戏的 Duckov_Data/Mods。
3. 重启游戏，在 Mod 管理中启用“强化等待时间修复”，放在 Harmony 后面。
4. 原 Instant Building Upgrade 可禁用；本补丁可独立工作。

卸载：退出游戏后删除 Duckov_Data/Mods/InstantPerkTimeFix。
已完成的强化不会因卸载而撤销。

## 构建

需要 .NET 8 SDK，以及自己安装的游戏和 Harmony。项目不包含或分发游戏、Unity、Harmony 的 DLL。

在项目目录执行（路径替换成自己的）：

~~~powershell
./scripts/build.ps1 -GameManagedDir 'E:\SteamLibrary\steamapps\common\Escape from Duckov\Duckov_Data\Managed' -HarmonyPath 'E:\SteamLibrary\steamapps\workshop\content\3167020\3589088839\0Harmony.dll'
~~~

产物位于 artifacts/InstantPerkTimeFix-v0.1.0.zip。构建脚本不会自动修改游戏安装。

## 实现

对 Perk 的 SubmitItemsAndBeginUnlocking、GetRemainingTime、GetProgress01、ConfirmUnlock 加 Harmony Prefix/Finalizer：
执行期间将 PerkRequirement.requireTime 上限临时设为 1 秒，退出方法时恢复原值，包括发生异常的情况。
不调用 ForceUnlock，不跳过原版支付与完成检查，没有网络通信和每帧扫描。

原 Instant Building Upgrade 仅拦截 RequireTime 属性。本补丁直接在相关流程执行期间调整底层值；
原问题是否由运行时内联引起尚未证实。

## 验证与限制

- v0.1.0 已通过编译，使用者反馈单人“肉体强化”生效。
- 联机模式和其他游戏版本未验证；仅覆盖使用 Perk 流程的功能。
- 不是所有建筑或其他计时系统的通用加速器。
- 游戏更新改变类型或方法后可能需要适配。成功加载日志包含 [InstantPerkTimeFix] Enabled。

## 版本

- 0.1.0：独立强化等待时间补丁，包含安装说明和可移植构建脚本。
