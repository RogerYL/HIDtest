using System;
using System.Collections.Generic;
using System.IO;

namespace HIDTest
{
    /// <summary>
    /// 设备句柄注册表，用于跟踪和获取已注册的设备句柄
    /// </summary>
    public static class DeviceHandleRegistry
    {
        // 存储设备路径和对应句柄的映射
        private static Dictionary<string, IntPtr> registeredHandles = new Dictionary<string, IntPtr>();

        // 存储通过系统钩子检测到的设备
        private static Dictionary<string, DateTime> detectedDevices = new Dictionary<string, DateTime>();

        // 存储所有检测到的设备路径（用于调试）
        private static List<string> allDetectedPaths = new List<string>();

        // 日志文件路径
        private static string logPath = Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), "device_log.txt");

        /// <summary>
        /// 写入日志
        /// </summary>
        /// <param name="message">日志消息</param>
        public static void WriteLog(string message)
        {
            try
            {
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
                File.AppendAllText(logPath, logMessage + Environment.NewLine);
                System.Diagnostics.Debug.WriteLine(logMessage);
            }
            catch
            {
                // 忽略日志写入错误
            }
        }

        /// <summary>
        /// 注册设备句柄
        /// </summary>
        /// <param name="devicePath">设备路径</param>
        /// <param name="handle">设备句柄</param>
        public static void RegisterHandle(string devicePath, IntPtr handle)
        {
            WriteLog($"尝试注册设备: {devicePath}");

            lock (registeredHandles)
            {
                registeredHandles[devicePath] = handle;
                detectedDevices[devicePath] = DateTime.Now;

                if (!allDetectedPaths.Contains(devicePath))
                {
                    allDetectedPaths.Add(devicePath);
                    WriteLog($"新设备添加到检测列表: {devicePath}");
                }
                else
                {
                    WriteLog($"设备已在检测列表中: {devicePath}");
                }

                WriteLog($"设备注册成功: {devicePath} (句柄: 0x{handle.ToInt64():X})");
            }
        }

        /// <summary>
        /// 注销设备句柄
        /// </summary>
        /// <param name="devicePath">设备路径</param>
        public static void UnregisterHandle(string devicePath)
        {
            WriteLog($"尝试注销设备: {devicePath}");

            lock (registeredHandles)
            {
                if (registeredHandles.ContainsKey(devicePath))
                {
                    IntPtr handle = registeredHandles[devicePath];
                    registeredHandles.Remove(devicePath);
                    WriteLog($"设备句柄已移除: {devicePath} (句柄: 0x{handle.ToInt64():X})");
                }

                if (detectedDevices.ContainsKey(devicePath))
                {
                    detectedDevices.Remove(devicePath);
                    WriteLog($"设备从检测时间列表移除: {devicePath}");
                }
            }
        }

        /// <summary>
        /// 获取已注册的设备句柄
        /// </summary>
        /// <param name="devicePath">设备路径</param>
        /// <returns>设备句柄，如果未找到返回IntPtr.Zero</returns>
        public static IntPtr GetRegisteredHandle(string devicePath)
        {
            lock (registeredHandles)
            {
                if (registeredHandles.ContainsKey(devicePath))
                {
                    IntPtr handle = registeredHandles[devicePath];
                    WriteLog($"找到已注册设备: {devicePath} (句柄: 0x{handle.ToInt64():X})");
                    return handle;
                }

                WriteLog($"未找到已注册设备: {devicePath}");
                return IntPtr.Zero;
            }
        }

        /// <summary>
        /// 获取所有已注册的设备路径
        /// </summary>
        /// <returns>设备路径列表</returns>
        public static List<string> GetRegisteredDevicePaths()
        {
            lock (registeredHandles)
            {
                WriteLog($"获取所有已注册设备，数量: {registeredHandles.Count}");
                return new List<string>(registeredHandles.Keys);
            }
        }

        /// <summary>
        /// 获取所有检测到的设备路径（用于调试）
        /// </summary>
        /// <returns>设备路径列表</returns>
        public static List<string> GetAllDetectedPaths()
        {
            lock (allDetectedPaths)
            {
                WriteLog($"获取所有检测到的设备，数量: {allDetectedPaths.Count}");
                return new List<string>(allDetectedPaths);
            }
        }

        /// <summary>
        /// 查找匹配的设备路径
        /// </summary>
        /// <param name="partialPath">部分路径</param>
        /// <returns>匹配的路径列表</returns>
        public static List<string> FindMatchingPaths(string partialPath)
        {
            var matches = new List<string>();
            lock (allDetectedPaths)
            {
                foreach (string path in allDetectedPaths)
                {
                    if (path.Contains(partialPath))
                    {
                        matches.Add(path);
                    }
                }
            }

            WriteLog($"查找匹配路径 '{partialPath}'，找到 {matches.Count} 个匹配项");
            return matches;
        }

        /// <summary>
        /// 清理所有注册的句柄
        /// </summary>
        public static void ClearAllHandles()
        {
            WriteLog("清理所有设备句柄");

            lock (registeredHandles)
            {
                registeredHandles.Clear();
                detectedDevices.Clear();
                allDetectedPaths.Clear();
            }
        }

        /// <summary>
        /// 获取设备最后检测时间
        /// </summary>
        /// <param name="devicePath">设备路径</param>
        /// <returns>最后检测时间</returns>
        public static DateTime GetDeviceLastDetected(string devicePath)
        {
            lock (detectedDevices)
            {
                if (detectedDevices.ContainsKey(devicePath))
                {
                    return detectedDevices[devicePath];
                }
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// 获取日志文件路径
        /// </summary>
        /// <returns>日志文件路径</returns>
        public static string GetLogPath()
        {
            return logPath;
        }
    }
}