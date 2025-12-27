namespace FireSecurity
{
    partial class EditDeviceForm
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
            this.editDeviceGridView = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDeviceName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtIpAddress = new System.Windows.Forms.TextBox();
            this.editDeviceSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.editDeviceGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // editDeviceGridView
            // 
            this.editDeviceGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.editDeviceGridView.Location = new System.Drawing.Point(12, 61);
            this.editDeviceGridView.Name = "editDeviceGridView";
            this.editDeviceGridView.RowHeadersWidth = 51;
            this.editDeviceGridView.RowTemplate.Height = 24;
            this.editDeviceGridView.Size = new System.Drawing.Size(758, 480);
            this.editDeviceGridView.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Название устройства";
            // 
            // txtDeviceName
            // 
            this.txtDeviceName.Location = new System.Drawing.Point(171, 23);
            this.txtDeviceName.Name = "txtDeviceName";
            this.txtDeviceName.Size = new System.Drawing.Size(150, 22);
            this.txtDeviceName.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(333, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "IP адрес";
            // 
            // txtIpAddress
            // 
            this.txtIpAddress.Location = new System.Drawing.Point(400, 23);
            this.txtIpAddress.Name = "txtIpAddress";
            this.txtIpAddress.Size = new System.Drawing.Size(150, 22);
            this.txtIpAddress.TabIndex = 4;
            // 
            // editDeviceSave
            // 
            this.editDeviceSave.Image = global::FireSecurity.Properties.Resources.save;
            this.editDeviceSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.editDeviceSave.Location = new System.Drawing.Point(561, 12);
            this.editDeviceSave.Name = "editDeviceSave";
            this.editDeviceSave.Size = new System.Drawing.Size(134, 43);
            this.editDeviceSave.TabIndex = 5;
            this.editDeviceSave.Text = "Сохранить";
            this.editDeviceSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.editDeviceSave.UseVisualStyleBackColor = true;
            this.editDeviceSave.Click += new System.EventHandler(this.editDeviceSave_Click);
            // 
            // EditDeviceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 553);
            this.Controls.Add(this.editDeviceSave);
            this.Controls.Add(this.txtIpAddress);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtDeviceName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.editDeviceGridView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "EditDeviceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Изменение параметров";
            ((System.ComponentModel.ISupportInitialize)(this.editDeviceGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView editDeviceGridView;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDeviceName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtIpAddress;
        private System.Windows.Forms.Button editDeviceSave;
    }
}