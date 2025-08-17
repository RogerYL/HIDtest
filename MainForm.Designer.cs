namespace HIDTest
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.devicePathLabel = new System.Windows.Forms.Label();
            this.VIDTextBox = new System.Windows.Forms.TextBox();
            this.getDevicePathButton = new System.Windows.Forms.Button();
            this.registeredDevicesLabel = new System.Windows.Forms.Label();
            this.registeredDevicesListBox = new System.Windows.Forms.ListBox();
            this.refreshButton = new System.Windows.Forms.Button();
            this.allDevicesLabel = new System.Windows.Forms.Label();
            this.allDevicesListBox = new System.Windows.Forms.ListBox();
            this.findKeyboardButton = new System.Windows.Forms.Button();
            this.showLogButton = new System.Windows.Forms.Button();
            this.rescanButton = new System.Windows.Forms.Button();
            this.LogTextBox = new System.Windows.Forms.TextBox();
            this.deviceDataLabel = new System.Windows.Forms.Label();
            this.inputTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.blockDataLogTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.blockButton = new System.Windows.Forms.Button();
            this.PIDTextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.targetDevicesListBox = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.refreshListButton = new System.Windows.Forms.Button();
            this.focusButton = new System.Windows.Forms.Button();
            this.listenerButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // devicePathLabel
            // 
            this.devicePathLabel.AutoSize = true;
            this.devicePathLabel.Location = new System.Drawing.Point(12, 15);
            this.devicePathLabel.Name = "devicePathLabel";
            this.devicePathLabel.Size = new System.Drawing.Size(35, 12);
            this.devicePathLabel.TabIndex = 0;
            this.devicePathLabel.Text = "VID：";
            // 
            // VIDTextBox
            // 
            this.VIDTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.VIDTextBox.Location = new System.Drawing.Point(53, 12);
            this.VIDTextBox.Name = "VIDTextBox";
            this.VIDTextBox.Size = new System.Drawing.Size(100, 21);
            this.VIDTextBox.TabIndex = 1;
            this.VIDTextBox.Text = "021345";
            // 
            // getDevicePathButton
            // 
            this.getDevicePathButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.getDevicePathButton.Location = new System.Drawing.Point(306, 10);
            this.getDevicePathButton.Name = "getDevicePathButton";
            this.getDevicePathButton.Size = new System.Drawing.Size(100, 23);
            this.getDevicePathButton.TabIndex = 2;
            this.getDevicePathButton.Text = "筛选";
            this.getDevicePathButton.UseVisualStyleBackColor = true;
            this.getDevicePathButton.Click += new System.EventHandler(this.getDevicePathButton_Click);
            // 
            // registeredDevicesLabel
            // 
            this.registeredDevicesLabel.AutoSize = true;
            this.registeredDevicesLabel.Location = new System.Drawing.Point(12, 36);
            this.registeredDevicesLabel.Name = "registeredDevicesLabel";
            this.registeredDevicesLabel.Size = new System.Drawing.Size(101, 12);
            this.registeredDevicesLabel.TabIndex = 5;
            this.registeredDevicesLabel.Text = "已注册的设备列表";
            // 
            // registeredDevicesListBox
            // 
            this.registeredDevicesListBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.registeredDevicesListBox.FormattingEnabled = true;
            this.registeredDevicesListBox.ItemHeight = 12;
            this.registeredDevicesListBox.Location = new System.Drawing.Point(14, 51);
            this.registeredDevicesListBox.Name = "registeredDevicesListBox";
            this.registeredDevicesListBox.Size = new System.Drawing.Size(820, 76);
            this.registeredDevicesListBox.TabIndex = 6;
            this.registeredDevicesListBox.SelectedIndexChanged += new System.EventHandler(this.registeredDevicesListBox_SelectedIndexChanged);
            // 
            // refreshButton
            // 
            this.refreshButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.refreshButton.Location = new System.Drawing.Point(734, 783);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(100, 23);
            this.refreshButton.TabIndex = 7;
            this.refreshButton.Text = "刷新列表";
            this.refreshButton.UseVisualStyleBackColor = true;
            this.refreshButton.Click += new System.EventHandler(this.RefreshButton_Click);
            // 
            // allDevicesLabel
            // 
            this.allDevicesLabel.AutoSize = true;
            this.allDevicesLabel.Location = new System.Drawing.Point(12, 130);
            this.allDevicesLabel.Name = "allDevicesLabel";
            this.allDevicesLabel.Size = new System.Drawing.Size(113, 12);
            this.allDevicesLabel.TabIndex = 8;
            this.allDevicesLabel.Text = "所有检测到的设备：";
            // 
            // allDevicesListBox
            // 
            this.allDevicesListBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.allDevicesListBox.FormattingEnabled = true;
            this.allDevicesListBox.ItemHeight = 12;
            this.allDevicesListBox.Location = new System.Drawing.Point(14, 145);
            this.allDevicesListBox.Name = "allDevicesListBox";
            this.allDevicesListBox.Size = new System.Drawing.Size(820, 112);
            this.allDevicesListBox.TabIndex = 9;
            this.allDevicesListBox.SelectedIndexChanged += new System.EventHandler(this.allDevicesListBox_SelectedIndexChanged);
            // 
            // findKeyboardButton
            // 
            this.findKeyboardButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.findKeyboardButton.Location = new System.Drawing.Point(12, 783);
            this.findKeyboardButton.Name = "findKeyboardButton";
            this.findKeyboardButton.Size = new System.Drawing.Size(100, 23);
            this.findKeyboardButton.TabIndex = 10;
            this.findKeyboardButton.Text = "查找键盘设备";
            this.findKeyboardButton.UseVisualStyleBackColor = true;
            this.findKeyboardButton.Click += new System.EventHandler(this.findKeyboardButton_Click);
            // 
            // showLogButton
            // 
            this.showLogButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.showLogButton.Location = new System.Drawing.Point(118, 783);
            this.showLogButton.Name = "showLogButton";
            this.showLogButton.Size = new System.Drawing.Size(100, 23);
            this.showLogButton.TabIndex = 11;
            this.showLogButton.Text = "查看日志";
            this.showLogButton.UseVisualStyleBackColor = true;
            this.showLogButton.Click += new System.EventHandler(this.showLogButton_Click);
            // 
            // rescanButton
            // 
            this.rescanButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.rescanButton.Location = new System.Drawing.Point(224, 783);
            this.rescanButton.Name = "rescanButton";
            this.rescanButton.Size = new System.Drawing.Size(100, 23);
            this.rescanButton.TabIndex = 12;
            this.rescanButton.Text = "重新扫描";
            this.rescanButton.UseVisualStyleBackColor = true;
            this.rescanButton.Click += new System.EventHandler(this.rescanButton_Click);
            // 
            // LogTextBox
            // 
            this.LogTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.LogTextBox.Location = new System.Drawing.Point(12, 420);
            this.LogTextBox.Multiline = true;
            this.LogTextBox.Name = "LogTextBox";
            this.LogTextBox.ReadOnly = true;
            this.LogTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.LogTextBox.Size = new System.Drawing.Size(820, 129);
            this.LogTextBox.TabIndex = 12;
            // 
            // deviceDataLabel
            // 
            this.deviceDataLabel.AutoSize = true;
            this.deviceDataLabel.Location = new System.Drawing.Point(10, 405);
            this.deviceDataLabel.Name = "deviceDataLabel";
            this.deviceDataLabel.Size = new System.Drawing.Size(83, 12);
            this.deviceDataLabel.TabIndex = 11;
            this.deviceDataLabel.Text = "设备输入数据:";
            // 
            // inputTextBox
            // 
            this.inputTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.inputTextBox.Enabled = false;
            this.inputTextBox.Location = new System.Drawing.Point(12, 381);
            this.inputTextBox.Name = "inputTextBox";
            this.inputTextBox.Size = new System.Drawing.Size(820, 21);
            this.inputTextBox.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 366);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 12);
            this.label1.TabIndex = 14;
            this.label1.Text = "测试输入:";
            // 
            // blockDataLogTextBox
            // 
            this.blockDataLogTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.blockDataLogTextBox.Location = new System.Drawing.Point(12, 567);
            this.blockDataLogTextBox.Multiline = true;
            this.blockDataLogTextBox.Name = "blockDataLogTextBox";
            this.blockDataLogTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.blockDataLogTextBox.Size = new System.Drawing.Size(820, 155);
            this.blockDataLogTextBox.TabIndex = 15;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 552);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 12);
            this.label2.TabIndex = 16;
            this.label2.Text = "拦截输入:";
            // 
            // blockButton
            // 
            this.blockButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.blockButton.Location = new System.Drawing.Point(518, 10);
            this.blockButton.Name = "blockButton";
            this.blockButton.Size = new System.Drawing.Size(100, 23);
            this.blockButton.TabIndex = 17;
            this.blockButton.Text = "开始拦截";
            this.blockButton.UseVisualStyleBackColor = true;
            this.blockButton.Click += new System.EventHandler(this.blockButton_Click);
            // 
            // PIDTextBox
            // 
            this.PIDTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PIDTextBox.Location = new System.Drawing.Point(200, 12);
            this.PIDTextBox.Name = "PIDTextBox";
            this.PIDTextBox.Size = new System.Drawing.Size(100, 21);
            this.PIDTextBox.TabIndex = 18;
            this.PIDTextBox.Text = "022c";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(159, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 12);
            this.label3.TabIndex = 19;
            this.label3.Text = "PID：";
            // 
            // targetDevicesListBox
            // 
            this.targetDevicesListBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.targetDevicesListBox.FormattingEnabled = true;
            this.targetDevicesListBox.ItemHeight = 12;
            this.targetDevicesListBox.Location = new System.Drawing.Point(12, 275);
            this.targetDevicesListBox.Name = "targetDevicesListBox";
            this.targetDevicesListBox.Size = new System.Drawing.Size(820, 88);
            this.targetDevicesListBox.TabIndex = 20;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 260);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 12);
            this.label4.TabIndex = 21;
            this.label4.Text = "目标设备：";
            // 
            // refreshListButton
            // 
            this.refreshListButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.refreshListButton.Location = new System.Drawing.Point(734, 10);
            this.refreshListButton.Name = "refreshListButton";
            this.refreshListButton.Size = new System.Drawing.Size(100, 23);
            this.refreshListButton.TabIndex = 22;
            this.refreshListButton.Text = "刷新";
            this.refreshListButton.UseVisualStyleBackColor = true;
            this.refreshListButton.Click += new System.EventHandler(this.refreshListButton_Click);
            // 
            // focusButton
            // 
            this.focusButton.Location = new System.Drawing.Point(628, 783);
            this.focusButton.Name = "focusButton";
            this.focusButton.Size = new System.Drawing.Size(100, 23);
            this.focusButton.TabIndex = 23;
            this.focusButton.Text = "聚焦按键";
            this.focusButton.UseVisualStyleBackColor = true;
            // 
            // listenerButton
            // 
            this.listenerButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.listenerButton.Location = new System.Drawing.Point(412, 10);
            this.listenerButton.Name = "listenerButton";
            this.listenerButton.Size = new System.Drawing.Size(100, 23);
            this.listenerButton.TabIndex = 24;
            this.listenerButton.Text = "开始监听";
            this.listenerButton.UseVisualStyleBackColor = true;
            this.listenerButton.Click += new System.EventHandler(this.listenerButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(841, 818);
            this.Controls.Add(this.listenerButton);
            this.Controls.Add(this.focusButton);
            this.Controls.Add(this.refreshListButton);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.targetDevicesListBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.PIDTextBox);
            this.Controls.Add(this.blockButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.blockDataLogTextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.inputTextBox);
            this.Controls.Add(this.findKeyboardButton);
            this.Controls.Add(this.allDevicesListBox);
            this.Controls.Add(this.allDevicesLabel);
            this.Controls.Add(this.refreshButton);
            this.Controls.Add(this.registeredDevicesListBox);
            this.Controls.Add(this.registeredDevicesLabel);
            this.Controls.Add(this.getDevicePathButton);
            this.Controls.Add(this.VIDTextBox);
            this.Controls.Add(this.devicePathLabel);
            this.Controls.Add(this.showLogButton);
            this.Controls.Add(this.rescanButton);
            this.Controls.Add(this.deviceDataLabel);
            this.Controls.Add(this.LogTextBox);
            this.Name = "MainForm";
            this.Text = "HID设备句柄获取工具";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label devicePathLabel;
        private System.Windows.Forms.TextBox VIDTextBox;
        private System.Windows.Forms.Button getDevicePathButton;
        private System.Windows.Forms.Label registeredDevicesLabel;
        private System.Windows.Forms.ListBox registeredDevicesListBox;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Label allDevicesLabel;
        private System.Windows.Forms.ListBox allDevicesListBox;
        private System.Windows.Forms.Button findKeyboardButton;
        private System.Windows.Forms.Button showLogButton;
        private System.Windows.Forms.Button rescanButton;
        private System.Windows.Forms.TextBox LogTextBox;
        private System.Windows.Forms.Label deviceDataLabel;
        private System.Windows.Forms.TextBox inputTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox blockDataLogTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button blockButton;
        private System.Windows.Forms.TextBox PIDTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox targetDevicesListBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button refreshListButton;
        private System.Windows.Forms.Button focusButton;
        private System.Windows.Forms.Button listenerButton;
    }
}