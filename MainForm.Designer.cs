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
            this.devicePathTextBox = new System.Windows.Forms.TextBox();
            this.getHandleButton = new System.Windows.Forms.Button();
            this.resultLabel = new System.Windows.Forms.Label();
            this.resultTextBox = new System.Windows.Forms.TextBox();
            this.registeredDevicesLabel = new System.Windows.Forms.Label();
            this.registeredDevicesListBox = new System.Windows.Forms.ListBox();
            this.refreshButton = new System.Windows.Forms.Button();
            this.allDevicesLabel = new System.Windows.Forms.Label();
            this.allDevicesListBox = new System.Windows.Forms.ListBox();
            this.findKeyboardButton = new System.Windows.Forms.Button();
            this.showLogButton = new System.Windows.Forms.Button();
            this.rescanButton = new System.Windows.Forms.Button();
            this.deviceDataTextBox = new System.Windows.Forms.TextBox();
            this.startReadingButton = new System.Windows.Forms.Button();
            this.deviceDataLabel = new System.Windows.Forms.Label();
            this.inputTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.blockDataTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.blockButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // devicePathLabel
            // 
            this.devicePathLabel.AutoSize = true;
            this.devicePathLabel.Location = new System.Drawing.Point(12, 15);
            this.devicePathLabel.Name = "devicePathLabel";
            this.devicePathLabel.Size = new System.Drawing.Size(65, 12);
            this.devicePathLabel.TabIndex = 0;
            this.devicePathLabel.Text = "设备路径：";
            // 
            // devicePathTextBox
            // 
            this.devicePathTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.devicePathTextBox.Location = new System.Drawing.Point(83, 12);
            this.devicePathTextBox.Name = "devicePathTextBox";
            this.devicePathTextBox.Size = new System.Drawing.Size(718, 21);
            this.devicePathTextBox.TabIndex = 1;
            this.devicePathTextBox.Text = "\\\\?\\HID#VID_046A&PID_01BC&MI_00#9&28aa8c14&0&0000#{884b96c3-56ef-11d1-bc8c-00a0c9" +
    "1405dd}";
            // 
            // getHandleButton
            // 
            this.getHandleButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.getHandleButton.Location = new System.Drawing.Point(812, 10);
            this.getHandleButton.Name = "getHandleButton";
            this.getHandleButton.Size = new System.Drawing.Size(100, 23);
            this.getHandleButton.TabIndex = 2;
            this.getHandleButton.Text = "获取设备句柄";
            this.getHandleButton.UseVisualStyleBackColor = true;
            this.getHandleButton.Click += new System.EventHandler(this.GetHandleButton_Click);
            // 
            // resultLabel
            // 
            this.resultLabel.AutoSize = true;
            this.resultLabel.Location = new System.Drawing.Point(12, 50);
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.Size = new System.Drawing.Size(65, 12);
            this.resultLabel.TabIndex = 3;
            this.resultLabel.Text = "设备句柄：";
            // 
            // resultTextBox
            // 
            this.resultTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.resultTextBox.Location = new System.Drawing.Point(83, 47);
            this.resultTextBox.Name = "resultTextBox";
            this.resultTextBox.ReadOnly = true;
            this.resultTextBox.Size = new System.Drawing.Size(718, 21);
            this.resultTextBox.TabIndex = 4;
            // 
            // registeredDevicesLabel
            // 
            this.registeredDevicesLabel.AutoSize = true;
            this.registeredDevicesLabel.Location = new System.Drawing.Point(12, 85);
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
            this.registeredDevicesListBox.Location = new System.Drawing.Point(14, 100);
            this.registeredDevicesListBox.Name = "registeredDevicesListBox";
            this.registeredDevicesListBox.Size = new System.Drawing.Size(898, 160);
            this.registeredDevicesListBox.TabIndex = 6;
            this.registeredDevicesListBox.SelectedIndexChanged += new System.EventHandler(this.registeredDevicesListBox_SelectedIndexChanged);
            // 
            // refreshButton
            // 
            this.refreshButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.refreshButton.Location = new System.Drawing.Point(812, 800);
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
            this.allDevicesLabel.Location = new System.Drawing.Point(12, 263);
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
            this.allDevicesListBox.Location = new System.Drawing.Point(14, 278);
            this.allDevicesListBox.Name = "allDevicesListBox";
            this.allDevicesListBox.Size = new System.Drawing.Size(898, 208);
            this.allDevicesListBox.TabIndex = 9;
            this.allDevicesListBox.SelectedIndexChanged += new System.EventHandler(this.allDevicesListBox_SelectedIndexChanged);
            // 
            // findKeyboardButton
            // 
            this.findKeyboardButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.findKeyboardButton.Location = new System.Drawing.Point(14, 800);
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
            this.showLogButton.Location = new System.Drawing.Point(120, 800);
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
            this.rescanButton.Location = new System.Drawing.Point(230, 800);
            this.rescanButton.Name = "rescanButton";
            this.rescanButton.Size = new System.Drawing.Size(100, 23);
            this.rescanButton.TabIndex = 12;
            this.rescanButton.Text = "重新扫描";
            this.rescanButton.UseVisualStyleBackColor = true;
            this.rescanButton.Click += new System.EventHandler(this.rescanButton_Click);
            // 
            // deviceDataTextBox
            // 
            this.deviceDataTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.deviceDataTextBox.Location = new System.Drawing.Point(12, 582);
            this.deviceDataTextBox.Multiline = true;
            this.deviceDataTextBox.Name = "deviceDataTextBox";
            this.deviceDataTextBox.ReadOnly = true;
            this.deviceDataTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.deviceDataTextBox.Size = new System.Drawing.Size(900, 212);
            this.deviceDataTextBox.TabIndex = 12;
            // 
            // startReadingButton
            // 
            this.startReadingButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.startReadingButton.Location = new System.Drawing.Point(812, 45);
            this.startReadingButton.Name = "startReadingButton";
            this.startReadingButton.Size = new System.Drawing.Size(100, 23);
            this.startReadingButton.TabIndex = 10;
            this.startReadingButton.Text = "开始读取";
            this.startReadingButton.UseVisualStyleBackColor = true;
            this.startReadingButton.Click += new System.EventHandler(this.startReadingButton_Click);
            // 
            // deviceDataLabel
            // 
            this.deviceDataLabel.AutoSize = true;
            this.deviceDataLabel.Location = new System.Drawing.Point(12, 567);
            this.deviceDataLabel.Name = "deviceDataLabel";
            this.deviceDataLabel.Size = new System.Drawing.Size(83, 12);
            this.deviceDataLabel.TabIndex = 11;
            this.deviceDataLabel.Text = "设备输入数据:";
            // 
            // inputTextBox
            // 
            this.inputTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.inputTextBox.Location = new System.Drawing.Point(14, 504);
            this.inputTextBox.Name = "inputTextBox";
            this.inputTextBox.Size = new System.Drawing.Size(898, 21);
            this.inputTextBox.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 489);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 12);
            this.label1.TabIndex = 14;
            this.label1.Text = "测试输入:";
            // 
            // blockDataTextBox
            // 
            this.blockDataTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.blockDataTextBox.Location = new System.Drawing.Point(14, 543);
            this.blockDataTextBox.Name = "blockDataTextBox";
            this.blockDataTextBox.Size = new System.Drawing.Size(898, 21);
            this.blockDataTextBox.TabIndex = 15;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 528);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 12);
            this.label2.TabIndex = 16;
            this.label2.Text = "拦截输入:";
            // 
            // blockButton
            // 
            this.blockButton.Location = new System.Drawing.Point(336, 800);
            this.blockButton.Name = "blockButton";
            this.blockButton.Size = new System.Drawing.Size(100, 23);
            this.blockButton.TabIndex = 17;
            this.blockButton.Text = "拦截";
            this.blockButton.UseVisualStyleBackColor = true;
            this.blockButton.Click += new System.EventHandler(this.blockButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(919, 835);
            this.Controls.Add(this.blockButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.blockDataTextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.inputTextBox);
            this.Controls.Add(this.findKeyboardButton);
            this.Controls.Add(this.allDevicesListBox);
            this.Controls.Add(this.allDevicesLabel);
            this.Controls.Add(this.refreshButton);
            this.Controls.Add(this.registeredDevicesListBox);
            this.Controls.Add(this.registeredDevicesLabel);
            this.Controls.Add(this.resultTextBox);
            this.Controls.Add(this.resultLabel);
            this.Controls.Add(this.getHandleButton);
            this.Controls.Add(this.devicePathTextBox);
            this.Controls.Add(this.devicePathLabel);
            this.Controls.Add(this.showLogButton);
            this.Controls.Add(this.rescanButton);
            this.Controls.Add(this.deviceDataLabel);
            this.Controls.Add(this.deviceDataTextBox);
            this.Controls.Add(this.startReadingButton);
            this.Name = "MainForm";
            this.Text = "HID设备句柄获取工具";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label devicePathLabel;
        private System.Windows.Forms.TextBox devicePathTextBox;
        private System.Windows.Forms.Button getHandleButton;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.TextBox resultTextBox;
        private System.Windows.Forms.Label registeredDevicesLabel;
        private System.Windows.Forms.ListBox registeredDevicesListBox;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Label allDevicesLabel;
        private System.Windows.Forms.ListBox allDevicesListBox;
        private System.Windows.Forms.Button findKeyboardButton;
        private System.Windows.Forms.Button showLogButton;
        private System.Windows.Forms.Button rescanButton;
        private System.Windows.Forms.TextBox deviceDataTextBox;
        private System.Windows.Forms.Button startReadingButton;
        private System.Windows.Forms.Label deviceDataLabel;
        private System.Windows.Forms.TextBox inputTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox blockDataTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button blockButton;
    }
}