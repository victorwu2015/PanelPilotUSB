# PanelPilotUSB

[English](README.md) · [六类组件清单](docs/widgets.md) · [通信协议](docs/protocol.md) · [参与开发](CONTRIBUTING.md)

Windows USB 副屏诊断工具。通过固定彩条图对比不同发送速率下的串口稳定性。无需安装硬件监控服务或虚拟显卡驱动。

原型在一块丛林豹 D215-NOR-FL7707N-9.16inch-hor 上实测，固件 3.2，分辨率 1920 × 462，USB 标识 33C3:7792。其他型号暂未验证。同尺寸或同 USB 标识不能保证兼容。

## 使用

1. 在安装了 .NET Framework 4.8 的 Windows 10 或 11 上打开项目目录，运行 `build.cmd`。构建时会执行 41 项离线检查。
2. 从系统托盘完全退出原厂控制程序，只连接一块受支持的屏幕。
3. 双击 `artifacts\PanelPilotUSB.exe`，回车选择 2 FPS。也可以输入 10 或 20。随后选择安装方向，1 为横屏，2 为顺时针竖屏，3 为倒置横屏，4 为逆时针竖屏。每次测试最多 15 分钟，按 Q 提前结束。

只查询型号可运行 `.\artifacts\PanelPilotUSB.exe probe`。画面倒置时运行 `.\artifacts\PanelPilotUSB.exe 2 --flip`。日志位于 `%LOCALAPPDATA%\PanelPilotUSB`。

程序退出后屏幕可能变黑。重新打开原厂软件可恢复原有显示。本程序不更新固件，不发送重启命令。测试画面仅用于诊断，当前版本未加入温度、天气等组件。

横屏布局为 1920 × 462，竖屏布局为 462 × 1920。竖屏已通过离线方向检查，尚未实机验证。命令行示例为 `.\artifacts\PanelPilotUSB.exe 2 --portrait`。
