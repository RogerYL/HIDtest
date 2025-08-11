# HIDTest 项目说明

这是一个用于测试和调试 HID（Human Interface Device）设备的 Windows 应用程序。该项目主要关注于与 HID 设备（如键盘）的交互，包括设备的检测、注册、读取输入数据以及设备事件的处理。

## 项目功能

- **设备检测与注册**：通过 `HidDeviceHookManager` 类，应用程序可以检测连接和断开的 HID 设备，并注册这些设备以供后续操作。
- **数据读取**：使用 `DeviceDataReader` 类，应用程序可以实时读取已注册设备的数据，并将这些数据显示在界面上。
- **设备事件处理**：应用程序能够响应设备的插入和移除事件，并更新用户界面以反映当前连接的设备列表。
- **日志记录**：所有检测到的设备路径和相关信息都会被记录下来，便于后续分析和调试。
- **键盘钩子**：通过 `WindowsApi` 类中的 Windows 钩子功能，应用程序可以拦截和处理全局键盘事件。

## 使用的技术

- **C#**：整个项目使用 C# 编写，充分利用了 .NET Framework 提供的功能。
- **Windows API**：通过 P/Invoke 调用 Windows API 函数，实现对 HID 设备的底层访问和控制。
- **WinForms**：用户界面基于 Windows Forms 构建，提供了直观的操作界面。

## 主要类和组件

- **`HidDeviceHookManager`**：负责管理 HID 设备的钩子，检测设备的插入和移除事件。
- **`DeviceDataReader`**：负责从已注册的 HID 设备中读取数据，并将数据解析后显示在界面上。
- **`DeviceHandleRegistry`**：管理设备句柄的注册和注销，确保设备资源的正确释放。
- **`MainForm`**：主窗体类，提供用户界面并与后台逻辑进行交互。
- **`WindowsApi`**：封装了与 Windows API 交互的函数，用于实现设备的底层操作和钩子功能。

## 安装与运行

1. 确保您的系统上安装了 .NET Framework 4.7.2 或更高版本。
2. 下载项目源代码并解压到本地目录。
3. 使用 Visual Studio 打开 `HIDTest.sln` 解决方案文件。
4. 构建解决方案并运行 `HIDTest` 项目。

## 贡献者指南

如果您希望为本项目做出贡献，请遵循以下步骤：

1. Fork 本项目仓库。
2. 创建一个新的分支 (`git checkout -b feature/new-feature`)。
3. 提交您的更改 (`git commit -am 'Add some feature'`)。
4. 推送至远程分支 (`git push origin feature/new-feature`)。
5. 创建一个 Pull Request。

## 许可证

本项目采用 MIT 许可证。详细信息请参阅 [LICENSE](LICENSE) 文件。