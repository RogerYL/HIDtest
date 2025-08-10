using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace HIDTest
{
    /// <summary>
    /// 使用系统钩子和设备通知的HID设备管理器
    /// </summary>
    public class HidDeviceHookManager : IDisposable
    {
        // Fields
        private IntPtr deviceNotificationHandle = IntPtr.Zero;
        private Guid hidGuid;
        private Guid keyboardGuid; // 键盘设备特定GUID

        public event EventHandler<HidDeviceEventArgs> DeviceArrived;
        public event EventHandler<HidDeviceEventArgs> DeviceRemoved;

        public HidDeviceHookManager()
        {
            DeviceHandleRegistry.WriteLog("HidDeviceHookManager 构造函数调用");

            // 获取HID设备GUID
            WindowsApi.HidD_GetHidGuid(out hidGuid);
            DeviceHandleRegistry.WriteLog($"获取HID GUID: {hidGuid}");

            // 键盘设备特定的GUID
            keyboardGuid = new Guid("{884b96c3-56ef-11d1-bc8c-00a0c91405dd}");
            DeviceHandleRegistry.WriteLog($"键盘设备 GUID: {keyboardGuid}");

            // 初始化时扫描现有设备（包括HID和键盘设备）
            ScanExistingDevices();
            ScanKeyboardDevices();
        }

        /// <summary>
        /// 尝试打开设备并获取句柄
        /// </summary>
        /// <param name="devicePath">设备路径</param>
        /// <returns>设备句柄，失败时返回IntPtr.Zero</returns>
        private IntPtr OpenDeviceHandle(string devicePath)
        {
            DeviceHandleRegistry.WriteLog($"尝试打开设备: {devicePath}");

            // 尝试不同的访问模式
            IntPtr[] handlesToTry = new IntPtr[4];

            // 1. 尝试读写模式
            handlesToTry[0] = WindowsApi.CreateFile(
                devicePath,
                WindowsApi.GENERIC_READ | WindowsApi.GENERIC_WRITE,
                WindowsApi.FILE_SHARE_READ | WindowsApi.FILE_SHARE_WRITE,
                IntPtr.Zero,
                WindowsApi.OPEN_EXISTING,
                WindowsApi.FILE_ATTRIBUTE_NORMAL,
                IntPtr.Zero);

            if (handlesToTry[0] != (IntPtr)(-1))
            {
                DeviceHandleRegistry.WriteLog($"设备打开成功 (读写模式): {devicePath} (句柄: 0x{handlesToTry[0].ToInt64():X})");
                return handlesToTry[0];
            }
            else
            {
                int errorCode = Marshal.GetLastWin32Error();
                DeviceHandleRegistry.WriteLog($"读写模式打开失败，错误代码: {errorCode}");
            }

            // 2. 尝试只读模式
            handlesToTry[1] = WindowsApi.CreateFile(
                devicePath,
                WindowsApi.GENERIC_READ,
                WindowsApi.FILE_SHARE_READ | WindowsApi.FILE_SHARE_WRITE,
                IntPtr.Zero,
                WindowsApi.OPEN_EXISTING,
                WindowsApi.FILE_ATTRIBUTE_NORMAL,
                IntPtr.Zero);

            if (handlesToTry[1] != (IntPtr)(-1))
            {
                DeviceHandleRegistry.WriteLog($"设备打开成功 (只读模式): {devicePath} (句柄: 0x{handlesToTry[1].ToInt64():X})");
                return handlesToTry[1];
            }
            else
            {
                int errorCode = Marshal.GetLastWin32Error();
                DeviceHandleRegistry.WriteLog($"只读模式打开失败，错误代码: {errorCode}");
            }

            // 3. 尝试只写模式
            handlesToTry[2] = WindowsApi.CreateFile(
                devicePath,
                WindowsApi.GENERIC_WRITE,
                WindowsApi.FILE_SHARE_READ | WindowsApi.FILE_SHARE_WRITE,
                IntPtr.Zero,
                WindowsApi.OPEN_EXISTING,
                WindowsApi.FILE_ATTRIBUTE_NORMAL,
                IntPtr.Zero);

            if (handlesToTry[2] != (IntPtr)(-1))
            {
                DeviceHandleRegistry.WriteLog($"设备打开成功 (只写模式): {devicePath} (句柄: 0x{handlesToTry[2].ToInt64():X})");
                return handlesToTry[2];
            }
            else
            {
                int errorCode = Marshal.GetLastWin32Error();
                DeviceHandleRegistry.WriteLog($"只写模式打开失败，错误代码: {errorCode}");
            }

            // 4. 尝试无访问权限模式
            handlesToTry[3] = WindowsApi.CreateFile(
                devicePath,
                0,
                WindowsApi.FILE_SHARE_READ | WindowsApi.FILE_SHARE_WRITE,
                IntPtr.Zero,
                WindowsApi.OPEN_EXISTING,
                WindowsApi.FILE_ATTRIBUTE_NORMAL,
                IntPtr.Zero);

            if (handlesToTry[3] != (IntPtr)(-1))
            {
                DeviceHandleRegistry.WriteLog($"设备打开成功 (无访问模式): {devicePath} (句柄: 0x{handlesToTry[3].ToInt64():X})");
                return handlesToTry[3];
            }
            else
            {
                int errorCode = Marshal.GetLastWin32Error();
                DeviceHandleRegistry.WriteLog($"无访问模式打开失败，错误代码: {errorCode}");
            }

            DeviceHandleRegistry.WriteLog($"所有访问模式都失败: {devicePath}");
            return IntPtr.Zero;
        }

        /// <summary>
        /// 扫描当前已连接的HID设备
        /// </summary>
        private void ScanExistingDevices()
        {
            DeviceHandleRegistry.WriteLog("开始扫描现有HID设备");
            ScanDevicesByGuid(hidGuid, "HID");
        }

        /// <summary>
        /// 扫描当前已连接的键盘设备
        /// </summary>
        private void ScanKeyboardDevices()
        {
            DeviceHandleRegistry.WriteLog("开始扫描现有键盘设备");
            ScanDevicesByGuid(keyboardGuid, "键盘");
        }

        /// <summary>
        /// 根据GUID扫描设备
        /// </summary>
        /// <param name="guid">设备GUID</param>
        /// <param name="deviceType">设备类型描述</param>
        private void ScanDevicesByGuid(Guid guid, string deviceType)
        {
            try
            {
                // 获取设备信息集
                IntPtr deviceInfoSet = WindowsApi.SetupDiGetClassDevs(
                    ref guid,
                    IntPtr.Zero,
                    IntPtr.Zero,
                    WindowsApi.DIGCF_PRESENT | WindowsApi.DIGCF_DEVICEINTERFACE);

                if (deviceInfoSet == IntPtr.Zero || deviceInfoSet == (IntPtr)(-1))
                {
                    int errorCode = Marshal.GetLastWin32Error();
                    DeviceHandleRegistry.WriteLog($"SetupDiGetClassDevs {deviceType} 失败，错误代码: {errorCode}");
                    return;
                }

                DeviceHandleRegistry.WriteLog($"SetupDiGetClassDevs {deviceType} 成功，设备信息集句柄: 0x{deviceInfoSet.ToInt64():X}");

                uint index = 0;
                while (true)
                {
                    // 初始化设备接口数据结构
                    WindowsApi.SP_DEVICE_INTERFACE_DATA deviceInterfaceData = new WindowsApi.SP_DEVICE_INTERFACE_DATA();
                    deviceInterfaceData.cbSize = Marshal.SizeOf(deviceInterfaceData);

                    // 枚举设备接口
                    bool result = WindowsApi.SetupDiEnumDeviceInterfaces(
                        deviceInfoSet,
                        IntPtr.Zero,
                        ref guid,
                        index,
                        ref deviceInterfaceData);

                    if (!result)
                    {
                        int errorCode = Marshal.GetLastWin32Error();
                        if (errorCode != 259) // ERROR_NO_MORE_ITEMS
                        {
                            DeviceHandleRegistry.WriteLog($"SetupDiEnumDeviceInterfaces {deviceType} 失败，索引: {index}, 错误代码: {errorCode}");
                        }
                        else
                        {
                            DeviceHandleRegistry.WriteLog($"设备枚举完成 {deviceType}，共找到 {index} 个设备");
                        }
                        break;
                    }

                    DeviceHandleRegistry.WriteLog($"找到 {deviceType} 设备接口，索引: {index}");

                    // 获取设备接口详细信息大小
                    uint requiredSize = 0;
                    WindowsApi.SetupDiGetDeviceInterfaceDetail(
                        deviceInfoSet,
                        ref deviceInterfaceData,
                        IntPtr.Zero,
                        0,
                        out requiredSize,
                        IntPtr.Zero);

                    if (requiredSize == 0)
                    {
                        int errorCode = Marshal.GetLastWin32Error();
                        DeviceHandleRegistry.WriteLog($"SetupDiGetDeviceInterfaceDetail {deviceType} 获取大小失败，错误代码: {errorCode}");
                        index++;
                        continue;
                    }

                    DeviceHandleRegistry.WriteLog($"{deviceType} 设备接口详细信息所需大小: {requiredSize}");

                    // 分配内存获取设备接口详细信息
                    IntPtr buffer = Marshal.AllocHGlobal((int)requiredSize);
                    try
                    {
                        // 设置结构体大小
                        if (Environment.Is64BitProcess)
                        {
                            Marshal.WriteInt32(buffer, 8); // 64位系统上cbSize为8
                        }
                        else
                        {
                            Marshal.WriteInt32(buffer, 4 + Marshal.SystemDefaultCharSize);
                        }

                        // 获取设备接口详细信息
                        bool detailResult = WindowsApi.SetupDiGetDeviceInterfaceDetail(
                            deviceInfoSet,
                            ref deviceInterfaceData,
                            buffer,
                            requiredSize,
                            out requiredSize,
                            IntPtr.Zero);

                        if (detailResult)
                        {
                            // 获取设备路径
                            IntPtr pathPtr = new IntPtr(buffer.ToInt64() + 4); // 跳过cbSize字段
                            string devicePath = Marshal.PtrToStringAuto(pathPtr);

                            DeviceHandleRegistry.WriteLog($"发现 {deviceType} 设备路径: {devicePath}");

                            // 尝试打开设备获取句柄
                            IntPtr handle = OpenDeviceHandle(devicePath);

                            // 注册设备和句柄
                            DeviceHandleRegistry.RegisterHandle(devicePath, handle);

                            // 触发设备到达事件
                            DeviceArrived?.Invoke(this, new HidDeviceEventArgs(devicePath, handle));
                        }
                        else
                        {
                            int errorCode = Marshal.GetLastWin32Error();
                            DeviceHandleRegistry.WriteLog($"SetupDiGetDeviceInterfaceDetail {deviceType} 获取详细信息失败，错误代码: {errorCode}");
                        }
                    }
                    finally
                    {
                        Marshal.FreeHGlobal(buffer);
                    }

                    index++;
                }

                // 清理设备信息集
                WindowsApi.SetupDiDestroyDeviceInfoList(deviceInfoSet);
                DeviceHandleRegistry.WriteLog($"{deviceType} 设备信息集清理完成");
            }
            catch (Exception ex)
            {
                DeviceHandleRegistry.WriteLog($"扫描 {deviceType} 设备时出错: {ex.Message}\n{ex.StackTrace}");
            }
        }

        /// <summary>
        /// 注册设备通知
        /// </summary>
        /// <param name="windowHandle">窗口句柄</param>
        public void RegisterHooks(IntPtr windowHandle)
        {
            DeviceHandleRegistry.WriteLog($"开始注册设备通知，窗口句柄: 0x{windowHandle.ToInt64():X}");
            RegisterDeviceNotification(windowHandle);
        }

        /// <summary>
        /// 注册设备通知
        /// </summary>
        /// <param name="windowHandle">窗口句柄</param>
        private void RegisterDeviceNotification(IntPtr windowHandle)
        {
            IntPtr broadcastInterface = IntPtr.Zero;
            try
            {
                DeviceHandleRegistry.WriteLog("创建设备接口通知过滤器");

                // 创建设备接口通知过滤器
                WindowsApi.DEV_BROADCAST_DEVICEINTERFACE deviceInterface = new WindowsApi.DEV_BROADCAST_DEVICEINTERFACE();
                deviceInterface.dbcc_size = Marshal.SizeOf(deviceInterface);
                deviceInterface.dbcc_devicetype = WindowsApi.DBT_DEVTYP_DEVICEINTERFACE;
                deviceInterface.dbcc_classguid = hidGuid;

                DeviceHandleRegistry.WriteLog($"设备接口大小: {deviceInterface.dbcc_size}, 类型: {deviceInterface.dbcc_devicetype}, GUID: {deviceInterface.dbcc_classguid}");

                // 分配内存
                int size = Marshal.SizeOf(deviceInterface);
                broadcastInterface = Marshal.AllocHGlobal(size);
                Marshal.StructureToPtr(deviceInterface, broadcastInterface, true);

                DeviceHandleRegistry.WriteLog("调用 RegisterDeviceNotification");

                // 注册设备通知
                deviceNotificationHandle = WindowsApi.RegisterDeviceNotification(
                    windowHandle,
                    broadcastInterface,
                    WindowsApi.DEVICE_NOTIFY_WINDOW_HANDLE);

                if (deviceNotificationHandle == IntPtr.Zero)
                {
                    int errorCode = Marshal.GetLastWin32Error();
                    DeviceHandleRegistry.WriteLog($"RegisterDeviceNotification 失败，错误代码: {errorCode}");
                }
                else
                {
                    DeviceHandleRegistry.WriteLog($"RegisterDeviceNotification 成功，句柄: 0x{deviceNotificationHandle.ToInt64():X}");
                }
            }
            finally
            {
                if (broadcastInterface != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(broadcastInterface);
                }
            }
        }

        /// <summary>
        /// 处理设备变更消息
        /// </summary>
        /// <param name="wParam">消息参数</param>
        /// <param name="lParam">消息参数</param>
        public void HandleDeviceChange(IntPtr wParam, IntPtr lParam)
        {
            DeviceHandleRegistry.WriteLog($"处理设备变更消息，wParam: 0x{wParam.ToInt64():X}, lParam: 0x{lParam.ToInt64():X}");

            switch (wParam.ToInt32())
            {
                case WindowsApi.DBT_DEVICEARRIVAL:
                    DeviceHandleRegistry.WriteLog("设备到达消息");
                    HandleDeviceArrival(lParam);
                    break;
                case WindowsApi.DBT_DEVICEREMOVECOMPLETE:
                    DeviceHandleRegistry.WriteLog("设备移除消息");
                    HandleDeviceRemoval(lParam);
                    break;
                default:
                    DeviceHandleRegistry.WriteLog($"未知设备消息类型: 0x{wParam.ToInt64():X}");
                    break;
            }
        }

        /// <summary>
        /// 处理设备到达事件
        /// </summary>
        /// <param name="lParam">设备信息指针</param>
        private void HandleDeviceArrival(IntPtr lParam)
        {
            try
            {
                DeviceHandleRegistry.WriteLog("开始处理设备到达事件");

                WindowsApi.DEV_BROADCAST_HDR header = (WindowsApi.DEV_BROADCAST_HDR)Marshal.PtrToStructure(lParam, typeof(WindowsApi.DEV_BROADCAST_HDR));
                DeviceHandleRegistry.WriteLog($"设备头信息 - 大小: {header.dbch_size}, 类型: {header.dbch_devicetype}, 保留: {header.dbch_reserved}");

                if (header.dbch_devicetype == WindowsApi.DBT_DEVTYP_DEVICEINTERFACE)
                {
                    DeviceHandleRegistry.WriteLog("设备类型匹配 DBT_DEVTYP_DEVICEINTERFACE");

                    WindowsApi.DEV_BROADCAST_DEVICEINTERFACE deviceInterface = (WindowsApi.DEV_BROADCAST_DEVICEINTERFACE)Marshal.PtrToStructure(
                        lParam, typeof(WindowsApi.DEV_BROADCAST_DEVICEINTERFACE));

                    string devicePath = deviceInterface.dbcc_name;
                    DeviceHandleRegistry.WriteLog($"设备路径: {devicePath}");

                    if (!string.IsNullOrEmpty(devicePath))
                    {
                        // 尝试打开设备获取句柄
                        IntPtr handle = OpenDeviceHandle(devicePath);

                        DeviceHandleRegistry.WriteLog($"注册设备路径到注册表: {devicePath} (句柄: 0x{handle.ToInt64():X})");
                        // 注册设备路径和句柄
                        DeviceHandleRegistry.RegisterHandle(devicePath, handle);

                        DeviceHandleRegistry.WriteLog($"触发 DeviceArrived 事件");
                        // 触发事件
                        DeviceArrived?.Invoke(this, new HidDeviceEventArgs(devicePath, handle));
                    }
                    else
                    {
                        DeviceHandleRegistry.WriteLog("设备路径为空");
                    }
                }
                else
                {
                    DeviceHandleRegistry.WriteLog($"设备类型不匹配，期望: {WindowsApi.DBT_DEVTYP_DEVICEINTERFACE}, 实际: {header.dbch_devicetype}");
                }
            }
            catch (Exception ex)
            {
                string errorMessage = $"处理设备到达事件时出错: {ex.Message}\n{ex.StackTrace}";
                DeviceHandleRegistry.WriteLog(errorMessage);
                System.Diagnostics.Debug.WriteLine(errorMessage);
            }
        }

        /// <summary>
        /// 处理设备移除事件
        /// </summary>
        /// <param name="lParam">设备信息指针</param>
        private void HandleDeviceRemoval(IntPtr lParam)
        {
            try
            {
                DeviceHandleRegistry.WriteLog("开始处理设备移除事件");

                WindowsApi.DEV_BROADCAST_HDR header = (WindowsApi.DEV_BROADCAST_HDR)Marshal.PtrToStructure(lParam, typeof(WindowsApi.DEV_BROADCAST_HDR));
                DeviceHandleRegistry.WriteLog($"设备头信息 - 大小: {header.dbch_size}, 类型: {header.dbch_devicetype}, 保留: {header.dbch_reserved}");

                if (header.dbch_devicetype == WindowsApi.DBT_DEVTYP_DEVICEINTERFACE)
                {
                    DeviceHandleRegistry.WriteLog("设备类型匹配 DBT_DEVTYP_DEVICEINTERFACE");

                    WindowsApi.DEV_BROADCAST_DEVICEINTERFACE deviceInterface = (WindowsApi.DEV_BROADCAST_DEVICEINTERFACE)Marshal.PtrToStructure(
                        lParam, typeof(WindowsApi.DEV_BROADCAST_DEVICEINTERFACE));

                    string devicePath = deviceInterface.dbcc_name;
                    DeviceHandleRegistry.WriteLog($"设备路径: {devicePath}");

                    if (!string.IsNullOrEmpty(devicePath))
                    {
                        // 获取已注册的句柄以便关闭
                        IntPtr handle = DeviceHandleRegistry.GetRegisteredHandle(devicePath);
                        if (handle != IntPtr.Zero && handle != (IntPtr)(-1))
                        {
                            DeviceHandleRegistry.WriteLog($"关闭设备句柄: 0x{handle.ToInt64():X}");
                            WindowsApi.CloseHandle(handle);
                        }

                        DeviceHandleRegistry.WriteLog($"从注册表注销设备: {devicePath}");
                        // 从注册表中注销句柄
                        DeviceHandleRegistry.UnregisterHandle(devicePath);

                        DeviceHandleRegistry.WriteLog($"触发 DeviceRemoved 事件");
                        DeviceRemoved?.Invoke(this, new HidDeviceEventArgs(devicePath, IntPtr.Zero));
                    }
                    else
                    {
                        DeviceHandleRegistry.WriteLog("设备路径为空");
                    }
                }
                else
                {
                    DeviceHandleRegistry.WriteLog($"设备类型不匹配，期望: {WindowsApi.DBT_DEVTYP_DEVICEINTERFACE}, 实际: {header.dbch_devicetype}");
                }
            }
            catch (Exception ex)
            {
                string errorMessage = $"处理设备移除事件时出错: {ex.Message}\n{ex.StackTrace}";
                DeviceHandleRegistry.WriteLog(errorMessage);
                System.Diagnostics.Debug.WriteLine(errorMessage);
            }
        }

        /// <summary>
        /// 获取所有已注册的设备路径
        /// </summary>
        /// <returns>设备路径列表</returns>
        public List<string> GetRegisteredDevicePaths()
        {
            DeviceHandleRegistry.WriteLog("获取已注册设备路径列表");
            return DeviceHandleRegistry.GetRegisteredDevicePaths();
        }

        /// <summary>
        /// 重新扫描设备
        /// </summary>
        public void RescanDevices()
        {
            DeviceHandleRegistry.WriteLog("重新扫描设备");
            ScanExistingDevices();
            ScanKeyboardDevices();
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            DeviceHandleRegistry.WriteLog("HidDeviceHookManager 释放资源");

            // 关闭所有已注册的句柄
            var devicePaths = DeviceHandleRegistry.GetRegisteredDevicePaths();
            foreach (string devicePath in devicePaths)
            {
                if (devicePath == "LOG_START") continue;

                IntPtr handle = DeviceHandleRegistry.GetRegisteredHandle(devicePath);
                if (handle != IntPtr.Zero && handle != (IntPtr)(-1))
                {
                    DeviceHandleRegistry.WriteLog($"释放设备句柄: {devicePath} (0x{handle.ToInt64():X})");
                    WindowsApi.CloseHandle(handle);
                }
            }

            // 注销设备通知
            if (deviceNotificationHandle != IntPtr.Zero)
            {
                DeviceHandleRegistry.WriteLog($"注销设备通知，句柄: 0x{deviceNotificationHandle.ToInt64():X}");
                WindowsApi.UnregisterDeviceNotification(deviceNotificationHandle);
                deviceNotificationHandle = IntPtr.Zero;
            }
        }
    }

    /// <summary>
    /// HID设备事件参数
    /// </summary>
    public class HidDeviceEventArgs : EventArgs
    {
        /// <summary>
        /// 设备路径
        /// </summary>
        public string DevicePath { get; private set; }

        /// <summary>
        /// 设备句柄
        /// </summary>
        public IntPtr DeviceHandle { get; private set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="devicePath">设备路径</param>
        /// <param name="deviceHandle">设备句柄</param>
        public HidDeviceEventArgs(string devicePath, IntPtr deviceHandle)
        {
            DevicePath = devicePath;
            DeviceHandle = deviceHandle;
        }
    }
}