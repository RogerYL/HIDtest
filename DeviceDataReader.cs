using System;
using System.Threading;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace HIDTest
{
    public class DeviceDataReader
    {
        private IntPtr deviceHandle;
        private string devicePath;
        private TextBox outputTextBox;
        private Thread readThread;
        private bool isReading;
        private CancellationTokenSource cancellationTokenSource;

        public DeviceDataReader(IntPtr handle, string path, TextBox textBox)
        {
            this.deviceHandle = handle;
            this.devicePath = path;
            this.outputTextBox = textBox;
        }

        public void StartReading()
        {
            if (isReading) return;

            isReading = true;
            cancellationTokenSource = new CancellationTokenSource();

            readThread = new Thread(ReadDataLoop)
            {
                IsBackground = true,
                Name = $"HIDReader_{devicePath.Substring(Math.Max(0, devicePath.Length - 10))}"
            };

            readThread.Start();
            AppendToTextBox($"开始读取设备 {devicePath} 的数据...");
        }

        private void ReadDataLoop()
        {
            try
            {
                byte[] buffer = new byte[256];
                bool firstAttempt = true;

                while (isReading && !cancellationTokenSource.Token.IsCancellationRequested)
                {
                    // 使用同步读取
                    bool result = WindowsApi.ReadFile(
                        deviceHandle,
                        buffer,
                        (uint)buffer.Length,
                        out uint bytesRead,
                        IntPtr.Zero);

                    if (result && bytesRead > 0)
                    {
                        ProcessInputData(buffer, bytesRead);
                        firstAttempt = false;
                    }
                    else
                    {
                        int errorCode = Marshal.GetLastWin32Error();

                        // 特别处理访问拒绝错误
                        if (errorCode == 5) // 访问被拒绝
                        {
                            if (firstAttempt)
                            {
                                AppendToTextBox($"访问被拒绝 (错误代码: {errorCode})。这是Windows对键盘设备的安全限制。");
                                AppendToTextBox("可能的解决方案:");
                                AppendToTextBox("1. 确保程序以管理员权限运行");
                                AppendToTextBox("2. 某些键盘设备由于安全策略无法直接访问");
                                AppendToTextBox("3. 考虑使用Raw Input API替代方案");
                                firstAttempt = false;
                            }
                            // 对于键盘设备，访问被拒绝是常见情况，我们不频繁报告
                            Thread.Sleep(500); // 较长的休眠时间
                        }
                        else if (errorCode == 0 || errorCode == 1167) // 设备未连接等错误
                        {
                            Thread.Sleep(100);
                        }
                        else
                        {
                            if (firstAttempt)
                            {
                                AppendToTextBox($"读取数据失败，错误代码: {errorCode}");
                                firstAttempt = false;
                            }
                            Thread.Sleep(200);
                        }
                    }

                    // 检查取消信号
                    if (cancellationTokenSource.Token.IsCancellationRequested)
                        break;
                }
            }
            catch (Exception ex)
            {
                AppendToTextBox($"读取数据时发生异常: {ex.Message}");
            }
            finally
            {
                isReading = false;
            }
        }

        private void ProcessInputData(byte[] data, uint length)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"[{DateTime.Now:HH:mm:ss.fff}] ");

            // 显示为十六进制格式
            for (int i = 0; i < length; i++)
            {
                sb.Append($"{data[i]:X2} ");
            }

            AppendToTextBox(sb.ToString());
        }

        private void AppendToTextBox(string text)
        {
            if (outputTextBox.InvokeRequired)
            {
                outputTextBox.Invoke(new Action<string>(AppendToTextBox), text);
            }
            else
            {
                outputTextBox.AppendText(text + Environment.NewLine);
                // 自动滚动到最后一行
                outputTextBox.SelectionStart = outputTextBox.Text.Length;
                outputTextBox.ScrollToCaret();
            }
        }

        public void StopReading()
        {
            isReading = false;
            cancellationTokenSource?.Cancel();

            if (readThread != null && readThread.IsAlive)
            {
                if (!readThread.Join(2000))
                {
                    // 等待超时
                }
            }
        }
    }
}