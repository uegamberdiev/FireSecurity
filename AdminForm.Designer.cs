namespace FireSecurity
{
    partial class AdminForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle25 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle26 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle27 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.server = new System.Windows.Forms.TabPage();
            this.saveConfigBtn = new System.Windows.Forms.Button();
            this.timerTxt = new System.Windows.Forms.TextBox();
            this.portTxt = new System.Windows.Forms.TextBox();
            this.ipTxt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.device = new System.Windows.Forms.TabPage();
            this.deviceDataGrid = new System.Windows.Forms.DataGridView();
            this.deleteDeviceBtn = new System.Windows.Forms.Button();
            this.editDeviceBtn = new System.Windows.Forms.Button();
            this.addDeviceBtn = new System.Windows.Forms.Button();
            this.users = new System.Windows.Forms.TabPage();
            this.userMainPl = new System.Windows.Forms.Panel();
            this.userPl = new System.Windows.Forms.Panel();
            this.cancelUserBtn = new System.Windows.Forms.Button();
            this.saveUserBtn = new System.Windows.Forms.Button();
            this.userStatusCb = new System.Windows.Forms.ComboBox();
            this.passWordTxt = new System.Windows.Forms.TextBox();
            this.userNameTxt = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.titelLb = new System.Windows.Forms.Label();
            this.deleteUserBtn = new System.Windows.Forms.Button();
            this.addUserBtn = new System.Windows.Forms.Button();
            this.userDataGrid = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.passTungusTxt = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.server.SuspendLayout();
            this.device.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.deviceDataGrid)).BeginInit();
            this.users.SuspendLayout();
            this.userMainPl.SuspendLayout();
            this.userPl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.userDataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.server);
            this.tabControl1.Controls.Add(this.device);
            this.tabControl1.Controls.Add(this.users);
            this.tabControl1.Location = new System.Drawing.Point(9, 10);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(568, 430);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // server
            // 
            this.server.Controls.Add(this.passTungusTxt);
            this.server.Controls.Add(this.saveConfigBtn);
            this.server.Controls.Add(this.timerTxt);
            this.server.Controls.Add(this.portTxt);
            this.server.Controls.Add(this.ipTxt);
            this.server.Controls.Add(this.label4);
            this.server.Controls.Add(this.label8);
            this.server.Controls.Add(this.label3);
            this.server.Controls.Add(this.label2);
            this.server.Controls.Add(this.label1);
            this.server.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.server.Location = new System.Drawing.Point(4, 22);
            this.server.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.server.Name = "server";
            this.server.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.server.Size = new System.Drawing.Size(560, 404);
            this.server.TabIndex = 0;
            this.server.Text = "Настройка сервера";
            this.server.UseVisualStyleBackColor = true;
            // 
            // saveConfigBtn
            // 
            this.saveConfigBtn.Image = global::FireSecurity.Properties.Resources.save;
            this.saveConfigBtn.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.saveConfigBtn.Location = new System.Drawing.Point(260, 230);
            this.saveConfigBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.saveConfigBtn.Name = "saveConfigBtn";
            this.saveConfigBtn.Size = new System.Drawing.Size(91, 55);
            this.saveConfigBtn.TabIndex = 4;
            this.saveConfigBtn.Text = "Сохранить";
            this.saveConfigBtn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.saveConfigBtn.UseVisualStyleBackColor = true;
            this.saveConfigBtn.Click += new System.EventHandler(this.saveConfigBtn_Click);
            // 
            // timerTxt
            // 
            this.timerTxt.Location = new System.Drawing.Point(290, 153);
            this.timerTxt.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.timerTxt.MaxLength = 2;
            this.timerTxt.Name = "timerTxt";
            this.timerTxt.Size = new System.Drawing.Size(61, 21);
            this.timerTxt.TabIndex = 3;
            // 
            // portTxt
            // 
            this.portTxt.Location = new System.Drawing.Point(290, 122);
            this.portTxt.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.portTxt.MaxLength = 5;
            this.portTxt.Name = "portTxt";
            this.portTxt.Size = new System.Drawing.Size(61, 21);
            this.portTxt.TabIndex = 2;
            // 
            // ipTxt
            // 
            this.ipTxt.Location = new System.Drawing.Point(290, 91);
            this.ipTxt.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ipTxt.MaxLength = 15;
            this.ipTxt.Name = "ipTxt";
            this.ipTxt.Size = new System.Drawing.Size(108, 21);
            this.ipTxt.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(355, 155);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(16, 15);
            this.label4.TabIndex = 0;
            this.label4.Text = "ч.";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(194, 146);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 32);
            this.label3.TabIndex = 0;
            this.label3.Text = "Автозапуск тунгуса через";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(246, 124);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "Порт";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(184, 93);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "IP адрес сервера";
            // 
            // device
            // 
            this.device.Controls.Add(this.deviceDataGrid);
            this.device.Controls.Add(this.deleteDeviceBtn);
            this.device.Controls.Add(this.editDeviceBtn);
            this.device.Controls.Add(this.addDeviceBtn);
            this.device.Location = new System.Drawing.Point(4, 22);
            this.device.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.device.Name = "device";
            this.device.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.device.Size = new System.Drawing.Size(560, 404);
            this.device.TabIndex = 1;
            this.device.Text = "Устройства";
            this.device.UseVisualStyleBackColor = true;
            // 
            // deviceDataGrid
            // 
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.deviceDataGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle19;
            this.deviceDataGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle20.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle20.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle20.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle20.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle20.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle20.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.deviceDataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle20;
            this.deviceDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle21.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle21.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle21.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle21.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle21.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.deviceDataGrid.DefaultCellStyle = dataGridViewCellStyle21;
            this.deviceDataGrid.Location = new System.Drawing.Point(4, 55);
            this.deviceDataGrid.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.deviceDataGrid.Name = "deviceDataGrid";
            this.deviceDataGrid.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle22.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle22.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle22.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle22.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle22.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle22.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.deviceDataGrid.RowHeadersDefaultCellStyle = dataGridViewCellStyle22;
            this.deviceDataGrid.RowHeadersVisible = false;
            this.deviceDataGrid.RowHeadersWidth = 51;
            dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.deviceDataGrid.RowsDefaultCellStyle = dataGridViewCellStyle23;
            this.deviceDataGrid.RowTemplate.Height = 24;
            this.deviceDataGrid.Size = new System.Drawing.Size(552, 346);
            this.deviceDataGrid.TabIndex = 3;
            // 
            // deleteDeviceBtn
            // 
            this.deleteDeviceBtn.Image = global::FireSecurity.Properties.Resources.device_delete;
            this.deleteDeviceBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.deleteDeviceBtn.Location = new System.Drawing.Point(352, 13);
            this.deleteDeviceBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.deleteDeviceBtn.Name = "deleteDeviceBtn";
            this.deleteDeviceBtn.Size = new System.Drawing.Size(154, 37);
            this.deleteDeviceBtn.TabIndex = 2;
            this.deleteDeviceBtn.Text = "Удалить устройство";
            this.deleteDeviceBtn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.deleteDeviceBtn.UseVisualStyleBackColor = true;
            this.deleteDeviceBtn.Click += new System.EventHandler(this.deleteDeviceBtn_Click);
            // 
            // editDeviceBtn
            // 
            this.editDeviceBtn.Image = global::FireSecurity.Properties.Resources.device_setting;
            this.editDeviceBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.editDeviceBtn.Location = new System.Drawing.Point(176, 13);
            this.editDeviceBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.editDeviceBtn.Name = "editDeviceBtn";
            this.editDeviceBtn.Size = new System.Drawing.Size(162, 37);
            this.editDeviceBtn.TabIndex = 1;
            this.editDeviceBtn.Text = "Изменить параметры";
            this.editDeviceBtn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.editDeviceBtn.UseVisualStyleBackColor = true;
            this.editDeviceBtn.Click += new System.EventHandler(this.editDeviceBtn_Click);
            // 
            // addDeviceBtn
            // 
            this.addDeviceBtn.Image = global::FireSecurity.Properties.Resources.add_device;
            this.addDeviceBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.addDeviceBtn.Location = new System.Drawing.Point(7, 13);
            this.addDeviceBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.addDeviceBtn.Name = "addDeviceBtn";
            this.addDeviceBtn.Size = new System.Drawing.Size(157, 37);
            this.addDeviceBtn.TabIndex = 0;
            this.addDeviceBtn.Text = "Добавить устройство";
            this.addDeviceBtn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.addDeviceBtn.UseVisualStyleBackColor = true;
            this.addDeviceBtn.Click += new System.EventHandler(this.addDeviceBtn_Click);
            // 
            // users
            // 
            this.users.Controls.Add(this.userMainPl);
            this.users.Location = new System.Drawing.Point(4, 22);
            this.users.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.users.Name = "users";
            this.users.Size = new System.Drawing.Size(560, 404);
            this.users.TabIndex = 2;
            this.users.Text = "Пользователи";
            this.users.UseVisualStyleBackColor = true;
            // 
            // userMainPl
            // 
            this.userMainPl.Controls.Add(this.userPl);
            this.userMainPl.Controls.Add(this.deleteUserBtn);
            this.userMainPl.Controls.Add(this.addUserBtn);
            this.userMainPl.Controls.Add(this.userDataGrid);
            this.userMainPl.Location = new System.Drawing.Point(2, 2);
            this.userMainPl.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.userMainPl.Name = "userMainPl";
            this.userMainPl.Size = new System.Drawing.Size(558, 401);
            this.userMainPl.TabIndex = 0;
            // 
            // userPl
            // 
            this.userPl.Controls.Add(this.cancelUserBtn);
            this.userPl.Controls.Add(this.saveUserBtn);
            this.userPl.Controls.Add(this.userStatusCb);
            this.userPl.Controls.Add(this.passWordTxt);
            this.userPl.Controls.Add(this.userNameTxt);
            this.userPl.Controls.Add(this.label7);
            this.userPl.Controls.Add(this.label6);
            this.userPl.Controls.Add(this.label5);
            this.userPl.Controls.Add(this.titelLb);
            this.userPl.Location = new System.Drawing.Point(98, 26);
            this.userPl.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.userPl.Name = "userPl";
            this.userPl.Size = new System.Drawing.Size(240, 262);
            this.userPl.TabIndex = 4;
            this.userPl.Visible = false;
            // 
            // cancelUserBtn
            // 
            this.cancelUserBtn.Image = global::FireSecurity.Properties.Resources.multiply;
            this.cancelUserBtn.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.cancelUserBtn.Location = new System.Drawing.Point(133, 191);
            this.cancelUserBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cancelUserBtn.Name = "cancelUserBtn";
            this.cancelUserBtn.Size = new System.Drawing.Size(69, 52);
            this.cancelUserBtn.TabIndex = 6;
            this.cancelUserBtn.Text = "Отмена";
            this.cancelUserBtn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.cancelUserBtn.UseVisualStyleBackColor = true;
            this.cancelUserBtn.Click += new System.EventHandler(this.cancelUserBtn_Click);
            // 
            // saveUserBtn
            // 
            this.saveUserBtn.Image = ((System.Drawing.Image)(resources.GetObject("saveUserBtn.Image")));
            this.saveUserBtn.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.saveUserBtn.Location = new System.Drawing.Point(52, 191);
            this.saveUserBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.saveUserBtn.Name = "saveUserBtn";
            this.saveUserBtn.Size = new System.Drawing.Size(76, 52);
            this.saveUserBtn.TabIndex = 5;
            this.saveUserBtn.Text = "Сохранить";
            this.saveUserBtn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.saveUserBtn.UseVisualStyleBackColor = true;
            this.saveUserBtn.Click += new System.EventHandler(this.saveUserBtn_Click);
            // 
            // userStatusCb
            // 
            this.userStatusCb.FormattingEnabled = true;
            this.userStatusCb.Items.AddRange(new object[] {
            "Администратор",
            "Пользователь"});
            this.userStatusCb.Location = new System.Drawing.Point(52, 157);
            this.userStatusCb.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.userStatusCb.Name = "userStatusCb";
            this.userStatusCb.Size = new System.Drawing.Size(151, 21);
            this.userStatusCb.TabIndex = 4;
            // 
            // passWordTxt
            // 
            this.passWordTxt.Location = new System.Drawing.Point(52, 106);
            this.passWordTxt.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.passWordTxt.Name = "passWordTxt";
            this.passWordTxt.Size = new System.Drawing.Size(151, 20);
            this.passWordTxt.TabIndex = 3;
            // 
            // userNameTxt
            // 
            this.userNameTxt.Location = new System.Drawing.Point(52, 54);
            this.userNameTxt.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.userNameTxt.Name = "userNameTxt";
            this.userNameTxt.Size = new System.Drawing.Size(151, 20);
            this.userNameTxt.TabIndex = 2;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(50, 137);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(115, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "Статус пользователя";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(50, 86);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 13);
            this.label6.TabIndex = 1;
            this.label6.Text = "Пароль";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(50, 35);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 13);
            this.label5.TabIndex = 1;
            this.label5.Text = "Имя пользователя";
            // 
            // titelLb
            // 
            this.titelLb.AutoSize = true;
            this.titelLb.Location = new System.Drawing.Point(10, 11);
            this.titelLb.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.titelLb.Name = "titelLb";
            this.titelLb.Size = new System.Drawing.Size(182, 13);
            this.titelLb.TabIndex = 0;
            this.titelLb.Text = "Добавление нового пользователя";
            // 
            // deleteUserBtn
            // 
            this.deleteUserBtn.Image = global::FireSecurity.Properties.Resources.remove_user;
            this.deleteUserBtn.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.deleteUserBtn.Location = new System.Drawing.Point(453, 83);
            this.deleteUserBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.deleteUserBtn.Name = "deleteUserBtn";
            this.deleteUserBtn.Size = new System.Drawing.Size(98, 54);
            this.deleteUserBtn.TabIndex = 3;
            this.deleteUserBtn.Text = "Удалить";
            this.deleteUserBtn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.deleteUserBtn.UseVisualStyleBackColor = true;
            this.deleteUserBtn.Click += new System.EventHandler(this.deleteUserBtn_Click);
            // 
            // addUserBtn
            // 
            this.addUserBtn.Image = global::FireSecurity.Properties.Resources.add_user;
            this.addUserBtn.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.addUserBtn.Location = new System.Drawing.Point(453, 11);
            this.addUserBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.addUserBtn.Name = "addUserBtn";
            this.addUserBtn.Size = new System.Drawing.Size(98, 54);
            this.addUserBtn.TabIndex = 1;
            this.addUserBtn.Text = "Добавить";
            this.addUserBtn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.addUserBtn.UseVisualStyleBackColor = true;
            this.addUserBtn.Click += new System.EventHandler(this.addUserBtn_Click);
            // 
            // userDataGrid
            // 
            this.userDataGrid.AllowUserToAddRows = false;
            this.userDataGrid.AllowUserToDeleteRows = false;
            this.userDataGrid.AllowUserToResizeColumns = false;
            this.userDataGrid.AllowUserToResizeRows = false;
            dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.userDataGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle24;
            dataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle25.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle25.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle25.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle25.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle25.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle25.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.userDataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle25;
            this.userDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.userDataGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3});
            dataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle26.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle26.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle26.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle26.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle26.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle26.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.userDataGrid.DefaultCellStyle = dataGridViewCellStyle26;
            this.userDataGrid.Location = new System.Drawing.Point(2, 2);
            this.userDataGrid.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.userDataGrid.Name = "userDataGrid";
            dataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle27.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle27.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle27.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle27.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle27.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle27.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.userDataGrid.RowHeadersDefaultCellStyle = dataGridViewCellStyle27;
            this.userDataGrid.RowHeadersVisible = false;
            this.userDataGrid.RowHeadersWidth = 51;
            this.userDataGrid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.userDataGrid.RowTemplate.Height = 24;
            this.userDataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.userDataGrid.Size = new System.Drawing.Size(444, 396);
            this.userDataGrid.TabIndex = 0;
            this.userDataGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.userDataGrid_CellClick);
            // 
            // Column1
            // 
            this.Column1.Frozen = true;
            this.Column1.HeaderText = "№ п/п";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column1.Width = 70;
            // 
            // Column2
            // 
            this.Column2.Frozen = true;
            this.Column2.HeaderText = "Пользователь";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column2.Width = 200;
            // 
            // Column3
            // 
            this.Column3.Frozen = true;
            this.Column3.HeaderText = "Тип пользователя";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column3.Width = 150;
            // 
            // passTungusTxt
            // 
            this.passTungusTxt.Location = new System.Drawing.Point(290, 189);
            this.passTungusTxt.MaxLength = 4;
            this.passTungusTxt.Name = "passTungusTxt";
            this.passTungusTxt.Size = new System.Drawing.Size(61, 21);
            this.passTungusTxt.TabIndex = 5;
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(191, 183);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(92, 32);
            this.label8.TabIndex = 0;
            this.label8.Text = "Пин код для запуска Тунгус";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(586, 449);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FireSecurity - панель администратора";
            this.Activated += new System.EventHandler(this.AdminForm_Activated);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AdminForm_FormClosed);
            this.tabControl1.ResumeLayout(false);
            this.server.ResumeLayout(false);
            this.server.PerformLayout();
            this.device.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.deviceDataGrid)).EndInit();
            this.users.ResumeLayout(false);
            this.userMainPl.ResumeLayout(false);
            this.userPl.ResumeLayout(false);
            this.userPl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.userDataGrid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage server;
        private System.Windows.Forms.TabPage device;
        private System.Windows.Forms.TabPage users;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox ipTxt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox timerTxt;
        private System.Windows.Forms.TextBox portTxt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button saveConfigBtn;
        private System.Windows.Forms.Panel userMainPl;
        private System.Windows.Forms.DataGridView userDataGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.Button deleteUserBtn;
        private System.Windows.Forms.Button addUserBtn;
        private System.Windows.Forms.Panel userPl;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.Label titelLb;
        private System.Windows.Forms.TextBox passWordTxt;
        private System.Windows.Forms.TextBox userNameTxt;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button cancelUserBtn;
        private System.Windows.Forms.Button saveUserBtn;
        private System.Windows.Forms.ComboBox userStatusCb;
        private System.Windows.Forms.Button addDeviceBtn;
        private System.Windows.Forms.Button editDeviceBtn;
        private System.Windows.Forms.Button deleteDeviceBtn;
        private System.Windows.Forms.DataGridView deviceDataGrid;
        private System.Windows.Forms.TextBox passTungusTxt;
        private System.Windows.Forms.Label label8;
    }
}