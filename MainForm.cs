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

namespace HIDTest
{
    public partial class MainForm : Form
    {
        private HidDeviceHookManager hookManager;
        private Timer updateTimer;
        private DeviceDataReader currentDataReader = null;
        private bool isRawInputRegistered = false;
        private bool isBlockingEnabled = false;
        private IntPtr hookId = IntPtr.Zero;
        private WindowsApi.LowLevelKeyboardProc hookProc;

        private Dictionary<ushort, string> virtualKeyMap = new Dictionary<ushort, string>
        {
            // 字母键 (A-Z)
            { 0x41, "A" }, { 0x42, "B" }, { 0x43, "C" }, { 0x44, "D" }, { 0x45, "E" },
            { 0x46, "F" }, { 0x47, "G" }, { 0x48, "H" }, { 0x49, "I" }, { 0x4A, "J" },
            { 0x4B, "K" }, { 0x4C, "L" }, { 0x4D, "M" }, { 0x4E, "N" }, { 0x4F, "O" },
            { 0x50, "P" }, { 0x51, "Q" }, { 0x52, "R" }, { 0x53, "S" }, { 0x54, "T" },
            { 0x55, "U" }, { 0x56, "V" }, { 0x57, "W" }, { 0x58, "X" }, { 0x59, "Y" },
            { 0x5A, "Z" },
    
            // 数字键 (0-9)
            { 0x30, "0" }, { 0x31, "1" }, { 0x32, "2" }, { 0x33, "3" }, { 0x34, "4" },
            { 0x35, "5" }, { 0x36, "6" }, { 0x37, "7" }, { 0x38, "8" }, { 0x39, "9" },
    
            // 功能键 (F1-F24)
            { 0x70, "F1" }, { 0x71, "F2" }, { 0x72, "F3" }, { 0x73, "F4" }, { 0x74, "F5" },
            { 0x75, "F6" }, { 0x76, "F7" }, { 0x77, "F8" }, { 0x78, "F9" }, { 0x79, "F10" },
            { 0x7A, "F11" }, { 0x7B, "F12" }, { 0x7C, "F13" }, { 0x7D, "F14" }, { 0x7E, "F15" },
            { 0x7F, "F16" }, { 0x80, "F17" }, { 0x81, "F18" }, { 0x82, "F19" }, { 0x83, "F20" },
            { 0x84, "F21" }, { 0x85, "F22" }, { 0x86, "F23" }, { 0x87, "F24" },
    
            // 控制键
            { 0x08, "Backspace" }, { 0x09, "Tab" }, { 0x0C, "Clear" }, { 0x0D, "Enter" },
            { 0x10, "Shift" }, { 0x11, "Ctrl" }, { 0x12, "Alt" }, { 0x13, "Pause" }, { 0x1B, "Escape" },
    
            // IME键
            { 0x15, "Kana" }, { 0x17, "Junja" }, { 0x18, "Final" }, { 0x19, "Hanja" }, { 0x1C, "Convert" },
            { 0x1D, "NonConvert" }, { 0x1E, "Accept" }, { 0x1F, "ModeChange" },
    
            // 空格和页面控制键
            { 0x20, "Space" }, { 0x21, "Page Up" }, { 0x22, "Page Down" }, { 0x23, "End" },
            { 0x24, "Home" }, { 0x25, "Left" }, { 0x26, "Up" }, { 0x27, "Right" }, { 0x28, "Down" },
            { 0x29, "Select" }, { 0x2A, "Print" }, { 0x2B, "Execute" }, { 0x2C, "Snapshot" },
            { 0x2D, "Insert" }, { 0x2E, "Delete" }, { 0x2F, "Help" },
    
            // 左右修饰键
            { 0xA0, "Left Shift" }, { 0xA1, "Right Shift" }, { 0xA2, "Left Ctrl" }, { 0xA3, "Right Ctrl" },
            { 0xA4, "Left Menu" }, { 0xA5, "Right Menu" },
    
            // 浏览器键
            { 0xA6, "Browser Back" }, { 0xA7, "Browser Forward" }, { 0xA8, "Browser Refresh" },
            { 0xA9, "Browser Stop" }, { 0xAA, "Browser Search" }, { 0xAB, "Browser Favorites" },
            { 0xAC, "Browser Home" },
    
            // 音量控制键
            { 0xAD, "Volume Mute" }, { 0xAE, "Volume Down" }, { 0xAF, "Volume Up" },
    
            // 媒体键
            { 0xB0, "Next Track" }, { 0xB1, "Previous Track" }, { 0xB2, "Stop" }, { 0xB3, "Play/Pause" },
            { 0xB4, "Mail" }, { 0xB5, "Media Select" }, { 0xB6, "App1" }, { 0xB7, "App2" },
    
            // 数字键盘
            { 0x60, "NumPad 0" }, { 0x61, "NumPad 1" }, { 0x62, "NumPad 2" }, { 0x63, "NumPad 3" },
            { 0x64, "NumPad 4" }, { 0x65, "NumPad 5" }, { 0x66, "NumPad 6" }, { 0x67, "NumPad 7" },
            { 0x68, "NumPad 8" }, { 0x69, "NumPad 9" }, { 0x6A, "Multiply" }, { 0x6B, "Add" },
            { 0x6C, "Separator" }, { 0x6D, "Subtract" }, { 0x6E, "Decimal" }, { 0x6F, "Divide" },
    
            // 标点符号和其他字符键
            { 0xBA, "OEM_1" }, { 0xBB, "OEM_Plus" }, { 0xBC, "OEM_Comma" }, { 0xBD, "OEM_Minus" },
            { 0xBE, "OEM_Period" }, { 0xBF, "OEM_2" }, { 0xC0, "OEM_3" }, { 0xDB, "OEM_4" },
            { 0xDC, "OEM_5" }, { 0xDD, "OEM_6" }, { 0xDE, "OEM_7" }, { 0xDF, "OEM_8" },
    
            // 特殊键
            { 0xE2, "OEM_102" }, { 0xE5, "Process" }, { 0xE7, "Packet" }, { 0xF6, "Attn" },
            { 0xF7, "CrSel" }, { 0xF8, "ExSel" }, { 0xF9, "Erase EOF" }, { 0xFA, "Play" },
            { 0xFB, "Zoom" }, { 0xFE, "PA1" },
    
            // 其他常用键
            { 0x14, "Caps Lock" }, { 0x90, "Num Lock" }, { 0x91, "Scroll Lock" },
            { 0x5B, "Left Windows" }, { 0x5C, "Right Windows" }, { 0x5D, "Application" },
            { 0x5F, "Sleep" }
        };
        private bool isShiftPressed = false;
        private bool isCtrlPressed = false;
        private bool isAltPressed = false;

        public MainForm()
        {
            InitializeComponent();

            hookManager = new HidDeviceHookManager();

            // 注册设备通知
            hookManager.RegisterHooks(this.Handle);

            // 订阅设备事件
            hookManager.DeviceArrived += HookManager_DeviceArrived;
            hookManager.DeviceRemoved += HookManager_DeviceRemoved;

            // 设置定时器定期更新设备列表
            updateTimer = new Timer();
            updateTimer.Interval = 2000000; // 每2000秒更新一次
            updateTimer.Tick += UpdateTimer_Tick;
            updateTimer.Start();

            // 检查是否以管理员权限运行
            CheckAdminRights();

            // 初始化设备列表
            UpdateDeviceList();

            // 注册Raw Input设备
            RegisterRawInputDevices();

            // 显示日志文件位置
            System.Diagnostics.Debug.WriteLine($"日志文件位置: {DeviceHandleRegistry.GetLogPath()}");
        }

        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            UpdateDeviceList();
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

            if (devicePathTextBox.Text.Equals(e.DevicePath, StringComparison.OrdinalIgnoreCase))
            {
                resultTextBox.Text = "设备已注册";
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
                    allDevicesListBox.Items.Add($"{devicePath} (句柄: 0x{handle.ToInt64():X})");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"更新设备列表时出错: {ex.Message}");
            }
        }

        private void GetHandleButton_Click(object sender, EventArgs e)
        {
            try
            {
                string devicePath = devicePathTextBox.Text.Trim();

                if (string.IsNullOrEmpty(devicePath))
                {
                    MessageBox.Show("请输入设备路径", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                System.Diagnostics.Debug.WriteLine($"用户点击获取句柄按钮，设备路径: {devicePath}");

                // 获取设备句柄
                IntPtr handle = DeviceHandleRegistry.GetRegisteredHandle(devicePath);

                if (handle != IntPtr.Zero)
                {
                    resultTextBox.Text = $"0x{handle.ToInt64():X}";
                    MessageBox.Show($"成功获取设备句柄:\n{devicePath}\n\n句柄值: 0x{handle.ToInt64():X}",
                        "设备句柄", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    resultTextBox.Text = "设备未注册";

                    // 检查是否在检测到的设备列表中
                    var allPaths = DeviceHandleRegistry.GetAllDetectedPaths();
                    bool isDetected = allPaths.Contains(devicePath);

                    if (isDetected)
                    {
                        MessageBox.Show("设备已被检测到，但未获取到有效句柄。\n\n" +
                                      "这可能是因为：\n" +
                                      "1. 设备权限限制（特别是键盘设备）\n" +
                                      "2. 设备正被其他程序使用\n" +
                                      "3. Windows安全策略限制",
                            "句柄获取失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        // 尝试查找匹配的路径
                        var matches = new List<string>();
                        try
                        {
                            matches = allPaths.Where(p =>
                                p.Contains(devicePath.Split('#').Length > 1 ? devicePath.Split('#')[1] : devicePath) ||
                                p.Contains(devicePath.Length > 4 ? devicePath.Substring(4) : devicePath)).ToList();
                        }
                        catch
                        {
                            matches = allPaths.Where(p => p.Contains(devicePath)).ToList();
                        }

                        if (matches.Count > 0)
                        {
                            StringBuilder message = new StringBuilder();
                            message.AppendLine("未找到完全匹配的设备，但找到以下相似设备：");
                            foreach (string match in matches)
                            {
                                IntPtr matchHandle = DeviceHandleRegistry.GetRegisteredHandle(match);
                                message.AppendLine($"{match} (句柄: 0x{matchHandle.ToInt64():X})");
                            }
                            resultTextBox.Text = "设备未找到";
                            MessageBox.Show(message.ToString(), "设备路径匹配", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            StringBuilder message = new StringBuilder();
                            message.AppendLine("设备未在系统中注册。");
                            message.AppendLine();
                            message.AppendLine("请检查：");
                            message.AppendLine("1. 键盘设备是否已连接");
                            message.AppendLine("2. 设备路径是否正确");
                            message.AppendLine("3. 是否以管理员权限运行");
                            message.AppendLine("4. 查看'所有检测到的设备'列表");
                            message.AppendLine();
                            message.AppendLine($"日志文件位置: {DeviceHandleRegistry.GetLogPath()}");
                            message.AppendLine("请查看日志文件获取详细调试信息。");

                            MessageBox.Show(message.ToString(), "设备未注册", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发生错误: {ex.Message}\n\n详细信息:\n{ex.StackTrace}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    devicePathTextBox.Text = devicePath;
                }
            }
        }

        private void allDevicesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (allDevicesListBox.SelectedIndex >= 0)
            {
                devicePathTextBox.Text = allDevicesListBox.SelectedItem.ToString();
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

        // 更新 startReadingButton_Click 方法
        private void startReadingButton_Click(object sender, EventArgs e)
        {
            try
            {
                string devicePath = devicePathTextBox.Text.Trim();

                if (string.IsNullOrEmpty(devicePath))
                {
                    MessageBox.Show("请输入设备路径", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 如果当前正在读取，则停止读取
                if (startReadingButton.Text == "停止读取")
                {
                    // 停止当前的读取操作
                    if (currentDataReader != null)
                    {
                        currentDataReader.StopReading();
                        currentDataReader = null;
                    }
                    startReadingButton.Text = "开始读取";
                    resultTextBox.AppendText("已停止读取设备数据\r\n");
                    return;
                }

                // 开始读取操作
                startReadingButton.Text = "停止读取";
                resultTextBox.AppendText($"开始监控输入设备: {devicePath}\r\n");

                // 检查是否是键盘设备
                bool isKeyboardDevice = devicePath.Contains("vid_046a&pid_01bc");
                if (isKeyboardDevice)
                {
                    resultTextBox.AppendText("检测到键盘设备，将使用Raw Input监控键盘输入\r\n");
                    if (!isRawInputRegistered)
                    {
                        resultTextBox.AppendText("警告: Raw Input未正确注册，键盘输入可能无法捕获\r\n");
                    }
                }
                else
                {
                    // 对于非键盘设备，尝试直接读取
                    IntPtr handle = DeviceHandleRegistry.GetRegisteredHandle(devicePath);

                    if (handle != IntPtr.Zero && handle != (IntPtr)(-1))
                    {
                        // 创建并启动数据读取器
                        currentDataReader = new DeviceDataReader(handle, devicePath, deviceDataTextBox);
                        currentDataReader.StartReading();
                        resultTextBox.AppendText($"使用直接读取模式监控设备\r\n");
                    }
                    else
                    {
                        resultTextBox.AppendText("无法获取设备句柄，将仅使用Raw Input监控\r\n");
                    }
                }

                resultTextBox.AppendText("请开始输入以测试...\r\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                startReadingButton.Text = "开始读取"; // 出错时恢复按钮状态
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
                    resultTextBox.AppendText("Raw Input设备注册成功\r\n");
                }
                else
                {
                    int error = Marshal.GetLastWin32Error();
                    System.Diagnostics.Debug.WriteLine($"Raw Input设备注册失败，错误代码: {error}");
                    resultTextBox.AppendText($"Raw Input设备注册失败，错误代码: {error}\r\n");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"注册Raw Input设备时出错: {ex.Message}");
                resultTextBox.AppendText($"注册Raw Input设备时出错: {ex.Message}\r\n");
            }
        }

        // 修改WndProc方法处理WM_INPUT消息
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WindowsApi.WM_DEVICECHANGE)
            {
                System.Diagnostics.Debug.WriteLine($"WndProc 接收 WM_DEVICECHANGE 消息: wParam=0x{m.WParam.ToInt64():X}, lParam=0x{m.LParam.ToInt64():X}");
            }
            else if (m.Msg == WindowsApi.WM_INPUT)
            {
                System.Diagnostics.Debug.WriteLine("WndProc 接收 WM_INPUT 消息");
                // 处理原始输入消息
                ProcessRawInput(m.LParam);
            }
            else if (m.Msg == WindowsApi.WM_CHAR && isBlockingEnabled)
            {
                // 如果启用了拦截并且消息发送到inputTextBox，则阻止字符输入
                if (m.HWnd == inputTextBox.Handle)
                {
                    // 不调用base.WndProc(m)来阻止字符显示
                    return;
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

                            if (raw.header.dwType == WindowsApi.RIM_TYPEKEYBOARD)
                            {
                                // 处理键盘数据
                                ProcessRawKeyboardData(raw.keyboard);
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"收到非键盘输入: Type={raw.header.dwType}");
                            }
                        }
                        else
                        {
                            int error = Marshal.GetLastWin32Error();
                            System.Diagnostics.Debug.WriteLine($"GetRawInputData failed with error: {error}");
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

        private void ProcessRawKeyboardData(WindowsApi.RAWKEYBOARD keyboard)
        {
            // 添加详细的调试输出
            System.Diagnostics.Debug.WriteLine($"收到键盘输入: MakeCode=0x{keyboard.MakeCode:X4}, VKey=0x{keyboard.VKey:X4}, Message=0x{keyboard.Message:X8}, Flags=0x{keyboard.Flags:X4}");

            // 只在开始读取时显示数据
            if (startReadingButton.Text == "停止读取")
            {
                // 跟踪修饰键状态
                TrackModifierKeys(keyboard);

                // 解析按键信息
                string keyInfo = ParseKeyInfo(keyboard);

                // 显示原始数据和解析结果
                StringBuilder sb = new StringBuilder();
                sb.Append($"[{DateTime.Now:HH:mm:ss.fff}] ");
                sb.Append($"原始: MakeCode=0x{keyboard.MakeCode:X4}, VKey=0x{keyboard.VKey:X4}, ");
                sb.Append($"解析: {keyInfo}");

                // 如果启用了拦截功能，将数据发送到blockDataTextBox
                if (isBlockingEnabled)
                {
                    AppendToBlockDataTextBox(sb.ToString());

                    // 阻止按键传递到其他应用程序（需要更复杂的实现）
                    // 这里我们只是在UI层面进行重定向显示
                }
                else
                {
                    // 正常显示到deviceDataTextBox
                    AppendToDeviceDataTextBox(sb.ToString());
                }

                // 如果启用了拦截功能，尝试阻止原始按键输入
                if (isBlockingEnabled)
                {
                    // 注意：完全阻止系统级键盘输入需要更复杂的实现
                    // 这里我们只实现显示层面的重定向
                }
            }
        }

        // 安全地向拦截数据TextBox添加文本
        private void AppendToBlockDataTextBox(string text)
        {
            if (blockDataTextBox.InvokeRequired)
            {
                blockDataTextBox.Invoke(new Action<string>(AppendToBlockDataTextBox), text);
            }
            else
            {
                blockDataTextBox.AppendText(text + Environment.NewLine);
                // 自动滚动到最后一行
                blockDataTextBox.SelectionStart = blockDataTextBox.Text.Length;
                blockDataTextBox.ScrollToCaret();
            }
        }

        // 跟踪修饰键状态
        private void TrackModifierKeys(WindowsApi.RAWKEYBOARD keyboard)
        {
            bool isKeyDown = (keyboard.Message == 0x0100 || keyboard.Message == 0x0104);
            bool isKeyUp = (keyboard.Message == 0x0101 || keyboard.Message == 0x0105);

            // 更新修饰键状态
            switch (keyboard.VKey)
            {
                case 0x10: // Shift
                case 0xA0: // Left Shift
                case 0xA1: // Right Shift
                    keyboardState.IsShiftPressed = isKeyDown;
                    break;
                case 0x11: // Ctrl
                case 0xA2: // Left Ctrl
                case 0xA3: // Right Ctrl
                    keyboardState.IsCtrlPressed = isKeyDown;
                    break;
                case 0x12: // Alt
                case 0xA4: // Left Menu
                case 0xA5: // Right Menu
                    keyboardState.IsAltPressed = isKeyDown;
                    break;
            }

            // 跟踪按下的键
            if (isKeyDown)
            {
                keyboardState.PressedKeys.Add(keyboard.VKey);
            }
            else if (isKeyUp)
            {
                keyboardState.PressedKeys.Remove(keyboard.VKey);
            }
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

        // 解析按键信息
        private string ParseKeyInfo(WindowsApi.RAWKEYBOARD keyboard)
        {
            StringBuilder result = new StringBuilder();

            // 添加修饰键状态
            if (keyboardState.IsShiftPressed) result.Append("[Shift]");
            if (keyboardState.IsCtrlPressed) result.Append("[Ctrl]");
            if (keyboardState.IsAltPressed) result.Append("[Alt]");

            // 判断是按下还是释放
            bool isKeyDown = (keyboard.Message == 0x0100 || keyboard.Message == 0x0104);
            bool isKeyUp = (keyboard.Message == 0x0101 || keyboard.Message == 0x0105);

            if (isKeyDown)
            {
                result.Append("按下 ");
            }
            else if (isKeyUp)
            {
                result.Append("释放 ");
            }
            else
            {
                result.Append($"消息0x{keyboard.Message:X8} ");
            }

            // 获取显示字符
            string displayChar = GetDisplayCharacter(keyboard);
            result.Append(displayChar);

            return result.ToString();
        }

        // 从虚拟键码获取字符表示
        private string GetCharFromVirtualKey(ushort vKey)
        {
            try
            {
                // 使用Windows API获取按键对应的字符
                byte[] keyboardState = new byte[256];

                // 设置修饰键状态
                if (isShiftPressed) keyboardState[0x10] = 0x80;
                if (isCtrlPressed) keyboardState[0x11] = 0x80;
                if (isAltPressed) keyboardState[0x12] = 0x80;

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
                    if (isShiftPressed) keyState[0x10] = 0x80;
                    if (isCtrlPressed) keyState[0x11] = 0x80;
                    if (isAltPressed) keyState[0x12] = 0x80;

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

        // 安全地向设备数据TextBox添加文本
        private void AppendToDeviceDataTextBox(string text)
        {
            if (deviceDataTextBox.InvokeRequired)
            {
                deviceDataTextBox.Invoke(new Action<string>(AppendToDeviceDataTextBox), text);
            }
            else
            {
                deviceDataTextBox.AppendText(text + Environment.NewLine);
                // 自动滚动到最后一行
                deviceDataTextBox.SelectionStart = deviceDataTextBox.Text.Length;
                deviceDataTextBox.ScrollToCaret();
            }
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
                resultTextBox.AppendText("键盘拦截功能已启用\r\n");
                blockDataTextBox.Clear();
                blockDataTextBox.AppendText("拦截数据开始:\r\n");

                // 安装键盘钩子
                InstallKeyboardHook();
            }
            else
            {
                blockButton.Text = "开始拦截";
                resultTextBox.AppendText("键盘拦截功能已禁用\r\n");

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
            if (nCode >= 0 && isBlockingEnabled)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                int scanCode = (Marshal.ReadInt32(lParam, 4) >> 16) & 0xFF;
                int flags = (Marshal.ReadInt32(lParam, 4) >> 24) & 0xFF;

                // 记录按键信息
                string keyInfo = $"拦截按键: VKCode=0x{vkCode:X4}, ScanCode=0x{scanCode:X4}";
                AppendToBlockDataTextBox($"[{DateTime.Now:HH:mm:ss.fff}] {keyInfo}");

                // 阻止按键传递给应用程序
                // 返回非零值以阻止按键传递
                return (IntPtr)1;
            }

            // 传递给下一个钩子
            return WindowsApi.CallNextHookEx(hookId, nCode, wParam, lParam);
        }
    }
}