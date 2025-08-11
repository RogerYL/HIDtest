using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Principal;
using System.Runtime.InteropServices;
using System.IO;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace HIDTest
{
    public partial class MainForm : Form
    {
        private HidDeviceHookManager hookManager;
        private Timer updateTimer;
        private bool isRawInputRegistered = false;
        private bool isBlockingEnabled = false;
        private bool isListeningEnabled = false;
        private IntPtr hookId = IntPtr.Zero;
        private WindowsApi.LowLevelKeyboardProc hookProc;

        private Dictionary<ushort, string> virtualKeyMap = new Dictionary<ushort, string>
        {
            // 数字键 (0-9)
            { 0x30, "0" }, { 0x31, "1" }, { 0x32, "2" }, { 0x33, "3" }, { 0x34, "4" },
            { 0x35, "5" }, { 0x36, "6" }, { 0x37, "7" }, { 0x38, "8" }, { 0x39, "9" },
    
            // 空格键
            { 0x20, " " },
    
            // 回车键
            { 0x0D, "Enter" },
    
            // 可选：小数点键
            { 0xBE, "." },
    
            // 可选：退格键
            { 0x08, "Backspace" }
        };

        public MainForm()
        {
            InitializeComponent();

            hookManager = new HidDeviceHookManager();

            // 注册设备通知
            hookManager.RegisterHooks(this.Handle);

            // 订阅设备事件
            hookManager.DeviceArrived += HookManager_DeviceArrived;
            hookManager.DeviceRemoved += HookManager_DeviceRemoved;

            // 检查是否以管理员权限运行
            CheckAdminRights();

            // 初始化设备列表
            UpdateDeviceList();

            // 注册Raw Input设备
            RegisterRawInputDevices();

            // 显示日志文件位置
            System.Diagnostics.Debug.WriteLine($"日志文件位置: {DeviceHandleRegistry.GetLogPath()}");
        }

        private void HookManager_DeviceArrived(object sender, HidDeviceEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"UI线程接收设备到达事件: {e.DevicePath}");

            if (this.InvokeRequired)
            {
                this.Invoke(new Action<object, HidDeviceEventArgs>(HookManager_DeviceArrived), sender, e);
                return;
            }

            UpdateDeviceList();

            if (VIDTextBox.Text.Equals(e.DevicePath, StringComparison.OrdinalIgnoreCase))
            {
                //resultTextBox.Text = "设备已注册";
                System.Diagnostics.Debug.WriteLine($"目标设备已到达并注册: {e.DevicePath}");
            }
        }

        private void HookManager_DeviceRemoved(object sender, HidDeviceEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"UI线程接收设备移除事件: {e.DevicePath}");

            if (this.InvokeRequired)
            {
                this.Invoke(new Action<object, HidDeviceEventArgs>(HookManager_DeviceRemoved), sender, e);
                return;
            }

            UpdateDeviceList();
        }

        private void CheckAdminRights()
        {
            bool isElevated;
            try
            {
                using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
                {
                    WindowsPrincipal principal = new WindowsPrincipal(identity);
                    isElevated = principal.IsInRole(WindowsBuiltInRole.Administrator);
                }
            }
            catch
            {
                isElevated = false;
            }

            if (!isElevated)
            {
                MessageBox.Show("建议以管理员权限运行此程序，以确保能正确检测HID键盘设备。",
                    "权限提醒", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateDeviceList()
        {
            try
            {
                var devicePaths = hookManager.GetRegisteredDevicePaths();
                registeredDevicesListBox.Items.Clear();

                foreach (string devicePath in devicePaths)
                {
                    if (devicePath == "LOG_START") continue; // 跳过日志标记

                    IntPtr handle = DeviceHandleRegistry.GetRegisteredHandle(devicePath);
                    DateTime lastDetected = DeviceHandleRegistry.GetDeviceLastDetected(devicePath);
                    registeredDevicesListBox.Items.Add($"{devicePath} (句柄: 0x{handle.ToInt64():X}) [{lastDetected:HH:mm:ss}]");
                }

                // 更新所有检测到的设备列表
                var allPaths = DeviceHandleRegistry.GetAllDetectedPaths(); 
                allDevicesListBox.Items.Clear();
                foreach (string devicePath in allPaths)
                {
                    if (devicePath == "LOG_START") continue; // 跳过日志标记

                    IntPtr handle = DeviceHandleRegistry.GetRegisteredHandle(devicePath);
                    //allDevicesListBox.Items.Add($"{devicePath} (句柄: 0x{handle.ToInt64():X})");
                    allDevicesListBox.Items.Add($"{devicePath}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"更新设备列表时出错: {ex.Message}");
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            UpdateDeviceList();

            var registeredCount = hookManager.GetRegisteredDevicePaths().Count - 1; // 减去LOG_START
            var totalCount = DeviceHandleRegistry.GetAllDetectedPaths().Count - 1; // 减去LOG_START

            MessageBox.Show($"设备列表已刷新\n\n" +
                          $"已注册设备: {registeredCount}\n" +
                          $"总检测设备: {totalCount}\n\n" +
                          $"日志文件位置: {DeviceHandleRegistry.GetLogPath()}",
                          "信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void registeredDevicesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (registeredDevicesListBox.SelectedIndex >= 0)
            {
                string selectedItem = registeredDevicesListBox.SelectedItem.ToString();
                // 提取设备路径（在方括号之前的部分）
                int bracketIndex = selectedItem.IndexOf(" [已注册]");
                if (bracketIndex > 0)
                {
                    string devicePath = selectedItem.Substring(0, bracketIndex);
                    VIDTextBox.Text = devicePath;
                }
            }
        }

        private void allDevicesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (allDevicesListBox.SelectedIndex >= 0)
            {
                VIDTextBox.Text = allDevicesListBox.SelectedItem.ToString();
            }
        }

        private void findKeyboardButton_Click(object sender, EventArgs e)
        {
            var allPaths = DeviceHandleRegistry.GetAllDetectedPaths();
            var keyboardPaths = new List<string>();

            foreach (string path in allPaths)
            {
                if (path == "LOG_START") continue; // 跳过日志标记

                string upperPath = path.ToUpper();
                if (upperPath.Contains("VID_") &&
                    upperPath.Contains("PID_") &&
                    (upperPath.Contains("KEYBOARD") || upperPath.Contains("HID")))
                {
                    keyboardPaths.Add(path);
                }
            }

            if (keyboardPaths.Count > 0)
            {
                StringBuilder message = new StringBuilder();
                message.AppendLine("找到以下可能的键盘设备：");
                foreach (string path in keyboardPaths)
                {
                    message.AppendLine(path);
                }
                MessageBox.Show(message.ToString(), "键盘设备查找结果", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("未找到明显的键盘设备。请查看'所有检测到的设备'列表手动查找。",
                    "查找结果", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void showLogButton_Click(object sender, EventArgs e)
        {
            string logPath = DeviceHandleRegistry.GetLogPath();
            if (File.Exists(logPath))
            {
                try
                {
                    System.Diagnostics.Process.Start("notepad.exe", logPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"无法打开日志文件: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("日志文件不存在", "信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 在 showLogButton_Click 方法后添加新的方法
        private void rescanButton_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("用户点击重新扫描按钮");
                hookManager.RescanDevices();
                UpdateDeviceList();

                MessageBox.Show("设备重新扫描完成", "信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"重新扫描时出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 注册Raw Input设备
        private void RegisterRawInputDevices()
        {
            try
            {
                WindowsApi.RAWINPUTDEVICE[] rid = new WindowsApi.RAWINPUTDEVICE[1];

                rid[0].usUsagePage = 0x01; // 通用桌面控件页面
                rid[0].usUsage = 0x06;     // 键盘使用类型
                rid[0].dwFlags = 0;        // 不需要特殊标志
                rid[0].hwndTarget = this.Handle; // 当前窗口句柄

                System.Diagnostics.Debug.WriteLine("正在注册Raw Input设备...");

                if (WindowsApi.RegisterRawInputDevices(rid, 1, (uint)Marshal.SizeOf(typeof(WindowsApi.RAWINPUTDEVICE))))
                {
                    isRawInputRegistered = true;
                    System.Diagnostics.Debug.WriteLine("Raw Input设备注册成功");
                    LogTextBox.AppendText("Raw Input设备注册成功\r\n");
                }
                else
                {
                    int error = Marshal.GetLastWin32Error();
                    System.Diagnostics.Debug.WriteLine($"Raw Input设备注册失败，错误代码: {error}");
                    LogTextBox.AppendText($"Raw Input设备注册失败，错误代码: {error}\r\n");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"注册Raw Input设备时出错: {ex.Message}");
                LogTextBox.AppendText($"注册Raw Input设备时出错: {ex.Message}\r\n");
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WindowsApi.WM_DEVICECHANGE)
            {
                System.Diagnostics.Debug.WriteLine($"WndProc 接收 WM_DEVICECHANGE 消息: wParam=0x{m.WParam.ToInt64():X}, lParam=0x{m.LParam.ToInt64():X}");
                if (isListeningEnabled)
                {
                    focusButton.Focus();
                }
            }
            else if (m.Msg == WindowsApi.WM_INPUT)
            {
                System.Diagnostics.Debug.WriteLine("WndProc 接收 WM_INPUT 消息");
                // 只有在监听功能启用时才处理WM_INPUT消息
                if (isListeningEnabled)
                {
                    focusButton.Focus();
                    ProcessRawInput(m.LParam);
                }
            }
            else if (m.Msg == WindowsApi.WM_CHAR)
            {
                // 如果启用了拦截，阻止字符输入
                if (isBlockingEnabled)
                {
                    // 不管消息发送到哪个控件，都阻止字符输入
                    if (m.HWnd == inputTextBox.Handle)
                    {
                        System.Diagnostics.Debug.WriteLine("成功拦截发送到inputTextBox的WM_CHAR消息");
                        // 不调用base.WndProc(m)来阻止字符显示
                        return;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("WM_CHAR消息未发送到inputTextBox");
                    }
                }
            }

            base.WndProc(ref m);

            // 处理设备变更消息
            if (m.Msg == WindowsApi.WM_DEVICECHANGE)
            {
                hookManager.HandleDeviceChange(m.WParam, m.LParam);
            }
        }

        // 处理Raw Input数据
        private void ProcessRawInput(IntPtr lParam)
        {
            try
            {
                uint dwSize = 0;

                // 获取所需缓冲区大小
                uint result = WindowsApi.GetRawInputData(
                    lParam,
                    WindowsApi.RID_INPUT,
                    IntPtr.Zero,
                    ref dwSize,
                    (uint)Marshal.SizeOf(typeof(WindowsApi.RAWINPUTHEADER)));

                if (dwSize > 0)
                {
                    IntPtr buffer = Marshal.AllocHGlobal((int)dwSize);
                    try
                    {
                        result = WindowsApi.GetRawInputData(
                            lParam,
                            WindowsApi.RID_INPUT,
                            buffer,
                            ref dwSize,
                            (uint)Marshal.SizeOf(typeof(WindowsApi.RAWINPUTHEADER)));

                        if (result > 0)
                        {
                            // 直接将整个缓冲区解析为RAWINPUT结构
                            WindowsApi.RAWINPUT raw = Marshal.PtrToStructure<WindowsApi.RAWINPUT>(buffer);

                            IntPtr deviceHandle = raw.header.hDevice;
                            string devicePath = GetDevicePathFromHandle(deviceHandle);
                            System.Diagnostics.Debug.WriteLine($"输入来自设备句柄: {deviceHandle}, 设备路径: {devicePath}\r\n");

                            if (raw.header.dwType == WindowsApi.RIM_TYPEKEYBOARD && CompareDevicePaths(devicePath))
                            {
                                // 处理键盘数据
                                ProcessRawKeyboardData(raw.keyboard);
                            }
                            else
                            {
                                LogTextBox.AppendText($"收到非目标键盘输入: Type={raw.header.dwType}\r\n");
                            }
                        }
                        else
                        {
                            int error = Marshal.GetLastWin32Error();
                            LogTextBox.AppendText($"GetRawInputData failed with error: {error}\r\n");
                        }
                    }
                    finally
                    {
                        Marshal.FreeHGlobal(buffer);
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("GetRawInputData返回的大小为0");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"处理Raw Input时出错: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"异常堆栈: {ex.StackTrace}");
            }
        }

        private bool CompareDevicePaths(string rawInputPath)
        {
            try
            {
                // 遍历targetDevicesListBox中的所有项目
                foreach (var item in targetDevicesListBox.Items)
                {
                    string targetDevicePath = item.ToString();

                    // 检查当前设备路径是否与目标设备路径匹配
                    if (string.Equals(rawInputPath, targetDevicePath, StringComparison.OrdinalIgnoreCase))
                    {
                        System.Diagnostics.Debug.WriteLine($"匹配到目标设备: {rawInputPath}");
                        return true;
                    }
                }

                System.Diagnostics.Debug.WriteLine($"未在目标设备列表中找到设备: {rawInputPath}");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"比较设备路径时出错: {ex.Message}");
                return false;
            }
        }

        private string GetDevicePathFromHandle(IntPtr deviceHandle)
        {
            uint deviceNameSize = 0;

            // 获取所需缓冲区大小
            if (WindowsApi.GetRawInputDeviceInfo(deviceHandle, WindowsApi.RIDI_DEVICENAME, IntPtr.Zero, ref deviceNameSize) != 0)
            {
                return string.Empty;
            }

            if (deviceNameSize <= 0) return string.Empty;

            IntPtr buffer = Marshal.AllocHGlobal((int)deviceNameSize);
            try
            {
                // 获取设备名称
                uint result = WindowsApi.GetRawInputDeviceInfo(deviceHandle, WindowsApi.RIDI_DEVICENAME, buffer, ref deviceNameSize);

                if (result > 0)
                {
                    // 使用ANSI方式解析（对于设备路径这是正确的）
                    string devicePath = Marshal.PtrToStringAnsi(buffer);
                    return devicePath?.TrimEnd('\0') ?? string.Empty;
                }
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }

            return string.Empty;
        }

        private HashSet<ushort> pressedKeys = new HashSet<ushort>();

        private void ProcessRawKeyboardData(WindowsApi.RAWKEYBOARD keyboard)
        {
            // 添加详细的调试输出
            System.Diagnostics.Debug.WriteLine($"收到键盘输入: MakeCode=0x{keyboard.MakeCode:X4}, VKey=0x{keyboard.VKey:X4}, Message=0x{keyboard.Message:X8}, Flags=0x{keyboard.Flags:X4}");

            // 只在按键按下时处理，避免重复记录
            bool isKeyDown = (keyboard.Message == WindowsApi.WM_KEYDOWN || keyboard.Message == WindowsApi.WM_SYSKEYDOWN);
            bool isKeyUp = (keyboard.Message == WindowsApi.WM_KEYUP || keyboard.Message == WindowsApi.WM_SYSKEYUP);

            // 更新按键状态
            if (isKeyDown)
            {
                // 如果按键已经按下，则忽略（避免重复处理）
                if (pressedKeys.Contains(keyboard.VKey))
                {
                    return;
                }

                // 记录按键已按下
                pressedKeys.Add(keyboard.VKey);
            }
            else if (isKeyUp)
            {
                // 移除按键状态
                pressedKeys.Remove(keyboard.VKey);
            }

            // 只在按键按下时处理字符
            if (isKeyDown)
            {
                // 直接获取显示字符
                string displayChar = GetDisplayCharacter(keyboard);

                // 如果是可识别的字符，则记录到日志中
                if (!string.IsNullOrEmpty(displayChar) && displayChar != $"[0x{keyboard.VKey:X4}]")
                {
                    // 显示原始数据和解析结果
                    StringBuilder sb = new StringBuilder();
                    sb.Append($"[{DateTime.Now:HH:mm:ss.fff}] ");
                    sb.Append(displayChar);

                    if (isBlockingEnabled)
                    {
                        // 如果启用了拦截功能，将数据发送到blockDataTextBox
                        AppendToBlockDataTextBox(sb.ToString());
                        // 在拦截模式下，清空inputTextBox中的数据
                        ClearInputTextBox();
                    }
                    else
                    {
                        // 处理输入到inputTextBox的逻辑
                        ProcessInputToTextBox(displayChar);
                        AppendToDeviceDataTextBox(sb.ToString());
                    }
                }
            }
        }

        private void AppendToBlockDataTextBox(string text)
        {
            if (blockDataLogTextBox.InvokeRequired)
            {
                blockDataLogTextBox.Invoke(new Action<string>(AppendToBlockDataTextBox), text);
            }
            else
            {
                blockDataLogTextBox.AppendText(text + Environment.NewLine);
                // 自动滚动到最后一行
                blockDataLogTextBox.SelectionStart = blockDataLogTextBox.Text.Length;
                blockDataLogTextBox.ScrollToCaret();
            }
        }

        private void AppendToDeviceDataTextBox(string text)
        {
            if (LogTextBox.InvokeRequired)
            {
                LogTextBox.Invoke(new Action<string>(AppendToDeviceDataTextBox), text);
            }
            else
            {
                LogTextBox.AppendText(text + Environment.NewLine);
                // 自动滚动到最后一行
                LogTextBox.SelectionStart = LogTextBox.Text.Length;
                LogTextBox.ScrollToCaret();
            }
        }

        private StringBuilder inputBuffer = new StringBuilder();
        private void ProcessInputToTextBox(string character)
        {
            if (inputTextBox.InvokeRequired)
            {
                inputTextBox.Invoke(new Action<string>(ProcessInputToTextBox), character);
            }
            else
            {
                // 只处理数字、小数点和空格字符
                if (character == " " || character == "." || (character.Length == 1 && char.IsDigit(character[0])))
                {
                    inputBuffer.Append(character);
                }
                else if (character == "Enter")
                {
                    // 当按下回车键时，检查缓冲区是否符合"空格数字回车"的模式
                    string bufferContent = inputBuffer.ToString();

                    // 检查是否以空格开头
                    if (bufferContent.StartsWith(" ") && bufferContent.Length > 1)
                    {
                        // 提取空格后的数据部分
                        string dataPart = bufferContent.Substring(1);

                        // 验证数据部分是否为有效的数字格式（可选小数点）
                        if (IsValidNumericFormat(dataPart))
                        {
                            // 清空inputTextBox中的前一次输入
                            inputTextBox.Clear();
                            // 添加新的输入（只有数据部分）
                            inputTextBox.AppendText(dataPart + Environment.NewLine);
                        }
                    }

                    // 清空缓冲区
                    inputBuffer.Clear();
                }
                else if (character == "Backspace")
                {
                    // 处理退格键
                    if (inputBuffer.Length > 0)
                    {
                        inputBuffer.Remove(inputBuffer.Length - 1, 1);
                    }
                }

                // 自动滚动到最后一行
                inputTextBox.SelectionStart = inputTextBox.Text.Length;
                inputTextBox.ScrollToCaret();
            }
        }

        // 安全地清空inputTextBox
        private void ClearInputTextBox()
        {
            if (inputTextBox.InvokeRequired)
            {
                inputTextBox.Invoke(new Action(ClearInputTextBox));
            }
            else
            {
                inputTextBox.Clear();
                // 自动滚动到最后一行
                inputTextBox.SelectionStart = inputTextBox.Text.Length;
                inputTextBox.ScrollToCaret();
            }
        }

        // 验证是否为有效的数字格式（包括小数点）
        private bool IsValidNumericFormat(string text)
        {
            if (string.IsNullOrEmpty(text))
                return false;

            // 检查是否只包含数字和最多一个小数点
            int dotCount = 0;
            foreach (char c in text)
            {
                if (c == '.')
                {
                    dotCount++;
                    if (dotCount > 1)
                        return false; // 多于一个小数点
                }
                else if (!char.IsDigit(c))
                {
                    return false; // 包含非数字和非小数点字符
                }
            }

            // 不能只有小数点
            return text != ".";
        }

        private string GetDisplayCharacter(WindowsApi.RAWKEYBOARD keyboard)
        {
            // 基于键盘状态和按键生成要显示的字符
            if (virtualKeyMap.ContainsKey(keyboard.VKey))
            {
                return virtualKeyMap[keyboard.VKey];
            }

            // 尝试获取实际字符
            string charResult = GetCharFromVirtualKey(keyboard.VKey);
            if (!string.IsNullOrEmpty(charResult))
            {
                return charResult;
            }

            return $"[0x{keyboard.VKey:X4}]";
        }

        // 从虚拟键码获取字符表示
        private string GetCharFromVirtualKey(ushort vKey)
        {
            try
            {
                // 使用Windows API获取按键对应的字符
                byte[] keyboardState = new byte[256];

                StringBuilder sb = new StringBuilder(10);
                int result = WindowsApi.ToUnicode(
                    vKey,
                    0, // 扫描码，这里简化处理
                    keyboardState,
                    sb,
                    sb.Capacity,
                    0);

                if (result > 0)
                {
                    return sb.ToString().Substring(0, result);
                }

                // 如果ToUnicode失败，尝试使用MapVirtualKey
                uint scanCode = WindowsApi.MapVirtualKey(vKey, 0); // MAPVK_VK_TO_VSC
                if (scanCode != 0)
                {
                    // 尝试使用ToAscii
                    byte[] keyState = new byte[256];

                    byte[] chars = new byte[2];
                    int asciiResult = WindowsApi.ToAscii(vKey, scanCode, keyState, chars, 0);
                    if (asciiResult == 1)
                    {
                        return ((char)chars[0]).ToString();
                    }
                    else if (asciiResult == 2)
                    {
                        return new string(new char[] { (char)chars[0], (char)chars[1] });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"获取字符时出错: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// 窗体关闭时确保释放资源
        /// </summary>
        /// <param name="e"></param>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 卸载键盘钩子
            UninstallKeyboardHook();

            updateTimer?.Stop();
            hookManager?.Dispose();
            base.OnFormClosing(e);
        }

        private void blockButton_Click(object sender, EventArgs e)
        {
            isBlockingEnabled = !isBlockingEnabled;

            if (isBlockingEnabled)
            {
                blockButton.Text = "停止拦截";
                LogTextBox.AppendText("键盘拦截功能已启用\r\n");
                blockDataLogTextBox.Clear();
                blockDataLogTextBox.AppendText("拦截数据开始:\r\n");

                // 安装键盘钩子
                InstallKeyboardHook();
            }
            else
            {
                blockButton.Text = "开始拦截";
                LogTextBox.AppendText("键盘拦截功能已禁用\r\n");

                // 卸载键盘钩子
                UninstallKeyboardHook();
            }
        }

        public class KeyboardState
        {
            public bool IsShiftPressed { get; set; }
            public bool IsCtrlPressed { get; set; }
            public bool IsAltPressed { get; set; }
            public HashSet<ushort> PressedKeys { get; set; } = new HashSet<ushort>();
        }

        private KeyboardState keyboardState = new KeyboardState();

        // 安装键盘钩子
        private void InstallKeyboardHook()
        {
            hookProc = HookCallback;
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                hookId = WindowsApi.SetWindowsHookEx(WindowsApi.WH_KEYBOARD_LL, hookProc,
                    WindowsApi.GetModuleHandle(curModule.ModuleName), 0);

                //hookId = WindowsApi.SetWindowsHookEx(WindowsApi.WH_KEYBOARD, hookProc,
                //    WindowsApi.GetModuleHandle(curModule.ModuleName), 0);

                if (hookId == IntPtr.Zero)
                {
                    int error = Marshal.GetLastWin32Error();
                    System.Diagnostics.Debug.WriteLine($"Hook installation failed: Error {error}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Hook installed successfully");
                }
            }
        }

        // 卸载键盘钩子
        private void UninstallKeyboardHook()
        {
            if (hookId != IntPtr.Zero)
            {
                WindowsApi.UnhookWindowsHookEx(hookId);
                hookId = IntPtr.Zero;
            }
        }

        // 键盘钩子回调函数
        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            System.Diagnostics.Debug.WriteLine($"HookCallback called: nCode={nCode}, wParam=0x{wParam.ToInt64():X}");

            if (nCode >= 0 && isBlockingEnabled)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                int scanCode = (Marshal.ReadInt32(lParam, 4) >> 16) & 0xFF;
                int flags = (Marshal.ReadInt32(lParam, 4) >> 24) & 0xFF;
                bool isKeyDown = (wParam.ToInt32() == 0x0100); // WM_KEYDOWN
                bool isKeyUp = (wParam.ToInt32() == 0x0101);   // WM_KEYUP

                // 记录按键信息
                string keyAction = isKeyDown ? "按下" : (isKeyUp ? "释放" : $"未知({wParam.ToInt32():X})");
                string keyInfo = $"钩子拦截: {keyAction} VKCode=0x{vkCode:X4}, ScanCode=0x{scanCode:X4}";
                AppendToBlockDataTextBox($"[{DateTime.Now:HH:mm:ss.fff}] {keyInfo}");

                // 阻止按键传递给应用程序
                // 返回非零值以阻止按键传递
                return (IntPtr)1;
            }

            // 传递给下一个钩子
            return WindowsApi.CallNextHookEx(hookId, nCode, wParam, lParam);
        }

        private void refreshListButton_Click(object sender, EventArgs e)
        {
            UpdateDeviceList();
        }

        private void getDevicePathButton_Click(object sender, EventArgs e)
        {
            try
            {
                // 清空之前的结果
                targetDevicesListBox.Items.Clear();

                // 获取用户输入的VID和PID
                string targetVid = VIDTextBox.Text.Trim();
                string targetPid = PIDTextBox.Text.Trim();

                // 验证输入
                if (string.IsNullOrEmpty(targetVid) || string.IsNullOrEmpty(targetPid))
                {
                    MessageBox.Show("请输入VID和PID", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LogTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] 错误: 请输入VID和PID\r\n");
                    return;
                }

                // 清理输入，移除可能的前缀
                if (targetVid.StartsWith("VID_", StringComparison.OrdinalIgnoreCase))
                {
                    targetVid = targetVid.Substring(4);
                }

                if (targetPid.StartsWith("PID_", StringComparison.OrdinalIgnoreCase))
                {
                    targetPid = targetPid.Substring(4);
                }

                LogTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] 开始查找设备: VID={targetVid}, PID={targetPid}\r\n");

                // 在所有设备列表中查找所有匹配的设备
                List<string> matchedDevicePaths = FindAllDevicesByVidPid(targetVid, targetPid);

                if (matchedDevicePaths.Count > 0)
                {
                    // 将找到的设备添加到targetDevicesListBox中（无论多少个）
                    foreach (string path in matchedDevicePaths)
                    {
                        targetDevicesListBox.Items.Add(path);
                    }

                    LogTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] 找到 {matchedDevicePaths.Count} 个匹配设备\r\n");

                    // 默认选择第一个设备
                    //devicePathTextBox.Text = matchedDevicePaths[0];
                    LogTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] 第一个设备已设置: {matchedDevicePaths[0]}\r\n");

                    string message = $"找到 {matchedDevicePaths.Count} 个匹配的设备。\n\n";
                    message += "设备列表已更新到目标设备列表框中。\n";
                    message += "第一个设备已设置到设备路径框中。";

                    MessageBox.Show(message, "查找成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    LogTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] 未找到匹配VID={targetVid}和PID={targetPid}的设备\r\n");

                    MessageBox.Show($"未找到匹配的设备。\n\n" +
                                  $"查找条件:\n" +
                                  $"VID: {targetVid}\n" +
                                  $"PID: {targetPid}\n\n" +
                                  $"请检查输入是否正确，或查看'所有检测到的设备'列表确认设备是否存在。",
                        "查找失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                string errorMsg = $"查找设备时发生错误: {ex.Message}";
                LogTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {errorMsg}\r\n");
                MessageBox.Show(errorMsg, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<string> FindAllDevicesByVidPid(string targetVid, string targetPid)
        {
            List<string> matchedDevices = new List<string>();

            try
            {
                // 构建搜索模式
                string vidPattern = $"vid_{targetVid}";
                string pidPattern = $"pid_{targetPid}";

                LogTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] 在 {allDevicesListBox.Items.Count} 个设备中搜索...\r\n");

                // 遍历所有设备列表
                foreach (var item in allDevicesListBox.Items)
                {
                    string deviceEntry = item.ToString();

                    // 使用正则表达式检查是否匹配
                    if (IsDeviceMatch(deviceEntry, vidPattern, pidPattern))
                    {
                        matchedDevices.Add(deviceEntry);
                        LogTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] 找到匹配设备: {deviceEntry}\r\n");
                    }
                }
            }
            catch (Exception ex)
            {
                LogTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] 查找设备时出错: {ex.Message}\r\n");
            }

            return matchedDevices;
        }

        private bool IsDeviceMatch(string devicePath, string vidPattern, string pidPattern)
        {
            try
            {
                // 转换为小写进行比较
                string lowerPath = devicePath.ToLower();
                string lowerVidPattern = vidPattern.ToLower();
                string lowerPidPattern = pidPattern.ToLower();

                // 检查是否同时包含VID和PID
                bool isMatch = lowerPath.Contains(lowerVidPattern) && lowerPath.Contains(lowerPidPattern);
                return isMatch;
            }
            catch
            {
                return false;
            }
        }

        private void listenerButton_Click(object sender, EventArgs e)
        {
            isListeningEnabled = !isListeningEnabled;

            if (isListeningEnabled)
            {
                listenerButton.Text = "停止监听";
                LogTextBox.AppendText("Raw Input监听功能已启用\r\n");
            }
            else
            {
                listenerButton.Text = "开始监听";
                LogTextBox.AppendText("Raw Input监听功能已禁用\r\n");
            }
        }
    }
}