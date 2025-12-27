namespace FireSecurity
{
    partial class DevicesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.nameDevice = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.ipAddress = new System.Windows.Forms.TextBox();
            this.tempLb = new System.Windows.Forms.Label();
            this.tempCmbx = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tempFLP = new System.Windows.Forms.FlowLayoutPanel();
            this.mqLb = new System.Windows.Forms.Label();
            this.mqCmbx = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.mqFLP = new System.Windows.Forms.FlowLayoutPanel();
            this.gerconFLP = new System.Windows.Forms.FlowLayoutPanel();
            this.gerconLb = new System.Windows.Forms.Label();
            this.gerconCmbx = new System.Windows.Forms.ComboBox();
            this.dvijFLP = new System.Windows.Forms.FlowLayoutPanel();
            this.dvijLb = new System.Windows.Forms.Label();
            this.dvijCmbx = new System.Windows.Forms.ComboBox();
            this.tungusFLP = new System.Windows.Forms.FlowLayoutPanel();
            this.tungusLb = new System.Windows.Forms.Label();
            this.tungusCmbx = new System.Windows.Forms.ComboBox();
            this.saveDeviceBtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Название устройства";
            // 
            // nameDevice
            // 
            this.nameDevice.Location = new System.Drawing.Point(164, 25);
            this.nameDevice.Name = "nameDevice";
            this.nameDevice.Size = new System.Drawing.Size(200, 22);
            this.nameDevice.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(399, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(200, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "IP адрес (заполнять через \".\")";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ipAddress
            // 
            this.ipAddress.Location = new System.Drawing.Point(614, 25);
            this.ipAddress.Name = "ipAddress";
            this.ipAddress.Size = new System.Drawing.Size(150, 22);
            this.ipAddress.TabIndex = 4;
            // 
            // tempLb
            // 
            this.tempLb.AutoSize = true;
            this.tempLb.Location = new System.Drawing.Point(19, 75);
            this.tempLb.Name = "tempLb";
            this.tempLb.Size = new System.Drawing.Size(145, 16);
            this.tempLb.TabIndex = 5;
            this.tempLb.Text = "Датчик температуры";
            // 
            // tempCmbx
            // 
            this.tempCmbx.FormattingEnabled = true;
            this.tempCmbx.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.tempCmbx.Location = new System.Drawing.Point(170, 72);
            this.tempCmbx.Name = "tempCmbx";
            this.tempCmbx.Size = new System.Drawing.Size(50, 24);
            this.tempCmbx.TabIndex = 6;
            this.tempCmbx.SelectedIndexChanged += new System.EventHandler(this.tempCmbx_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(458, 75);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(26, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "шт.";
            // 
            // tempFLP
            // 
            this.tempFLP.AutoScroll = true;
            this.tempFLP.Location = new System.Drawing.Point(12, 102);
            this.tempFLP.Name = "tempFLP";
            this.tempFLP.Size = new System.Drawing.Size(280, 632);
            this.tempFLP.TabIndex = 8;
            // 
            // mqLb
            // 
            this.mqLb.AutoSize = true;
            this.mqLb.Location = new System.Drawing.Point(309, 75);
            this.mqLb.Name = "mqLb";
            this.mqLb.Size = new System.Drawing.Size(87, 16);
            this.mqLb.TabIndex = 9;
            this.mqLb.Text = "Датчик газа";
            // 
            // mqCmbx
            // 
            this.mqCmbx.FormattingEnabled = true;
            this.mqCmbx.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.mqCmbx.Location = new System.Drawing.Point(402, 72);
            this.mqCmbx.Name = "mqCmbx";
            this.mqCmbx.Size = new System.Drawing.Size(50, 24);
            this.mqCmbx.TabIndex = 10;
            this.mqCmbx.SelectedIndexChanged += new System.EventHandler(this.mqCmbx_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1271, 75);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(26, 16);
            this.label6.TabIndex = 11;
            this.label6.Text = "шт.";
            // 
            // mqFLP
            // 
            this.mqFLP.AutoScroll = true;
            this.mqFLP.Location = new System.Drawing.Point(298, 102);
            this.mqFLP.Name = "mqFLP";
            this.mqFLP.Size = new System.Drawing.Size(280, 632);
            this.mqFLP.TabIndex = 12;
            // 
            // gerconFLP
            // 
            this.gerconFLP.AutoScroll = true;
            this.gerconFLP.Location = new System.Drawing.Point(584, 102);
            this.gerconFLP.Name = "gerconFLP";
            this.gerconFLP.Size = new System.Drawing.Size(280, 632);
            this.gerconFLP.TabIndex = 13;
            // 
            // gerconLb
            // 
            this.gerconLb.AutoSize = true;
            this.gerconLb.Location = new System.Drawing.Point(589, 74);
            this.gerconLb.Name = "gerconLb";
            this.gerconLb.Size = new System.Drawing.Size(118, 16);
            this.gerconLb.TabIndex = 14;
            this.gerconLb.Text = "Датчик вскрытия";
            // 
            // gerconCmbx
            // 
            this.gerconCmbx.FormattingEnabled = true;
            this.gerconCmbx.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.gerconCmbx.Location = new System.Drawing.Point(713, 72);
            this.gerconCmbx.Name = "gerconCmbx";
            this.gerconCmbx.Size = new System.Drawing.Size(50, 24);
            this.gerconCmbx.TabIndex = 15;
            this.gerconCmbx.SelectedIndexChanged += new System.EventHandler(this.gerconCmbx_SelectedIndexChanged);
            // 
            // dvijFLP
            // 
            this.dvijFLP.AutoScroll = true;
            this.dvijFLP.Location = new System.Drawing.Point(870, 102);
            this.dvijFLP.Name = "dvijFLP";
            this.dvijFLP.Size = new System.Drawing.Size(280, 632);
            this.dvijFLP.TabIndex = 16;
            // 
            // dvijLb
            // 
            this.dvijLb.AutoSize = true;
            this.dvijLb.Location = new System.Drawing.Point(870, 73);
            this.dvijLb.Name = "dvijLb";
            this.dvijLb.Size = new System.Drawing.Size(121, 16);
            this.dvijLb.TabIndex = 17;
            this.dvijLb.Text = "Датчик движения";
            // 
            // dvijCmbx
            // 
            this.dvijCmbx.FormattingEnabled = true;
            this.dvijCmbx.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.dvijCmbx.Location = new System.Drawing.Point(997, 72);
            this.dvijCmbx.Name = "dvijCmbx";
            this.dvijCmbx.Size = new System.Drawing.Size(50, 24);
            this.dvijCmbx.TabIndex = 18;
            this.dvijCmbx.SelectedIndexChanged += new System.EventHandler(this.dvijCmbx_SelectedIndexChanged);
            // 
            // tungusFLP
            // 
            this.tungusFLP.AutoScroll = true;
            this.tungusFLP.Location = new System.Drawing.Point(1156, 102);
            this.tungusFLP.Name = "tungusFLP";
            this.tungusFLP.Size = new System.Drawing.Size(280, 632);
            this.tungusFLP.TabIndex = 19;
            // 
            // tungusLb
            // 
            this.tungusLb.AutoSize = true;
            this.tungusLb.Location = new System.Drawing.Point(1156, 74);
            this.tungusLb.Name = "tungusLb";
            this.tungusLb.Size = new System.Drawing.Size(53, 16);
            this.tungusLb.TabIndex = 20;
            this.tungusLb.Text = "Тунгус";
            // 
            // tungusCmbx
            // 
            this.tungusCmbx.AutoCompleteCustomSource.AddRange(new string[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.tungusCmbx.FormattingEnabled = true;
            this.tungusCmbx.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.tungusCmbx.Location = new System.Drawing.Point(1215, 71);
            this.tungusCmbx.Name = "tungusCmbx";
            this.tungusCmbx.Size = new System.Drawing.Size(50, 24);
            this.tungusCmbx.TabIndex = 21;
            this.tungusCmbx.SelectedIndexChanged += new System.EventHandler(this.tungusCmbx_SelectedIndexChanged);
            // 
            // saveDeviceBtn
            // 
            this.saveDeviceBtn.Image = global::FireSecurity.Properties.Resources.save;
            this.saveDeviceBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.saveDeviceBtn.Location = new System.Drawing.Point(792, 12);
            this.saveDeviceBtn.Name = "saveDeviceBtn";
            this.saveDeviceBtn.Size = new System.Drawing.Size(136, 49);
            this.saveDeviceBtn.TabIndex = 22;
            this.saveDeviceBtn.Text = "Сохранить";
            this.saveDeviceBtn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.saveDeviceBtn.UseVisualStyleBackColor = true;
            this.saveDeviceBtn.Click += new System.EventHandler(this.saveDeviceBtn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(226, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "шт.";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(769, 75);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 16);
            this.label5.TabIndex = 7;
            this.label5.Text = "шт.";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(1053, 75);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(26, 16);
            this.label7.TabIndex = 7;
            this.label7.Text = "шт.";
            // 
            // DevicesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1462, 753);
            this.Controls.Add(this.saveDeviceBtn);
            this.Controls.Add(this.tungusCmbx);
            this.Controls.Add(this.tungusLb);
            this.Controls.Add(this.tungusFLP);
            this.Controls.Add(this.dvijCmbx);
            this.Controls.Add(this.dvijLb);
            this.Controls.Add(this.dvijFLP);
            this.Controls.Add(this.gerconCmbx);
            this.Controls.Add(this.gerconLb);
            this.Controls.Add(this.gerconFLP);
            this.Controls.Add(this.mqFLP);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.mqCmbx);
            this.Controls.Add(this.mqLb);
            this.Controls.Add(this.tempFLP);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tempCmbx);
            this.Controls.Add(this.tempLb);
            this.Controls.Add(this.ipAddress);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.nameDevice);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "DevicesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Добавление нового устройства";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.DevicesForm_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox nameDevice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox ipAddress;
        private System.Windows.Forms.Label tempLb;
        private System.Windows.Forms.ComboBox tempCmbx;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.FlowLayoutPanel tempFLP;
        private System.Windows.Forms.Label mqLb;
        private System.Windows.Forms.ComboBox mqCmbx;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.FlowLayoutPanel mqFLP;
        private System.Windows.Forms.FlowLayoutPanel gerconFLP;
        private System.Windows.Forms.Label gerconLb;
        private System.Windows.Forms.ComboBox gerconCmbx;
        private System.Windows.Forms.FlowLayoutPanel dvijFLP;
        private System.Windows.Forms.Label dvijLb;
        private System.Windows.Forms.ComboBox dvijCmbx;
        private System.Windows.Forms.FlowLayoutPanel tungusFLP;
        private System.Windows.Forms.Label tungusLb;
        private System.Windows.Forms.ComboBox tungusCmbx;
        private System.Windows.Forms.Button saveDeviceBtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
    }
}