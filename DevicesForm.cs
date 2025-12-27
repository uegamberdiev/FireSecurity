using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FireSecurity
{
    public partial class DevicesForm : Form
    {
        private AdminForm _adminForm;
        public DevicesForm(AdminForm adminForm)
        {
            InitializeComponent();
            _adminForm = adminForm;
        }
        private int SaveDevice(string name, string ipAddress)
        {
            using (var con = new SqliteConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
            {
                con.Open();
                string sql = "INSERT INTO Devices (deviceName, ipAddress) VALUES (@name, @ip); SELECT last_insert_rowid();";
                using (var cmd = new SqliteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@ip", ipAddress);
                    return Convert.ToInt32(cmd.ExecuteScalar()); // вернем Id устройства
                }
            }
        }
        private void SaveAnalogGroup(SqliteConnection con, FlowLayoutPanel panel, int deviceId)
        {
            foreach (GroupBox group in panel.Controls.OfType<GroupBox>())
            {
                string name = group.Text;
                decimal maxValue = 0;
                string desc = "";

                foreach (Control ctrl in group.Controls)
                {
                    if (ctrl is NumericUpDown num && ctrl.Name.StartsWith("numThreshold"))
                        maxValue = num.Value;
                    if (ctrl is TextBox tb && ctrl.Name.StartsWith("txtDesc"))
                        desc = tb.Text;
                }

                string sql = "INSERT INTO Sensors (deviceID, typeSensor, maxValue, description) VALUES (@deviceID, @typeSensor, @maxValue, @description)";
                using (var cmd = new SqliteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@deviceID", deviceId);
                    cmd.Parameters.AddWithValue("@typeSensor", name);
                    cmd.Parameters.AddWithValue("@maxValue", maxValue);
                    cmd.Parameters.AddWithValue("@description", desc);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        private void SaveDigitalGroup(SqliteConnection con, FlowLayoutPanel panel, int deviceId)
        {
            foreach (GroupBox group in panel.Controls.OfType<GroupBox>())
            {
                string name = group.Text;
                string desc = "";

                foreach (Control ctrl in group.Controls)
                {
                    if (ctrl is TextBox tb && ctrl.Name.StartsWith("txtDesc"))
                        desc = tb.Text;
                }

                string sql = "INSERT INTO Sensors (deviceID, typeSensor, maxValue, description) VALUES (@deviceID, @typeSensor, 1, @description)";
                using (var cmd = new SqliteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@deviceID", deviceId);
                    cmd.Parameters.AddWithValue("@typeSensor", name);
                    cmd.Parameters.AddWithValue("@description", desc);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        private GroupBox CreateAnalogGroup(int index, string name)
        {
            GroupBox group = new GroupBox();
            group.Text = $"{name} {index}";
            group.Width = 180;
            group.Height = 80;

            // Пороговое значение
            Label lblThreshold = new Label() { Text = "Порог:", Left = 10, Top = 20, AutoSize = true };
            NumericUpDown numThreshold = new NumericUpDown() { Left = 70, Top = 18, Width = 50, Name = $"numThreshold_{index}", Maximum = 999 };

            // Описание
            Label lblDesc = new Label() { Text = "Описание:", Left = 10, Top = 50, AutoSize = true };
            TextBox txtDesc = new TextBox() { Left = 70, Top = 48, Width = 100, Name = $"txtDesc_{index}" };

            // Добавляем элементы в группу
            group.Controls.Add(lblThreshold);
            group.Controls.Add(numThreshold);
            group.Controls.Add(lblDesc);
            group.Controls.Add(txtDesc);

            return group;
        }

        private GroupBox CreateDigitalGroup(int index, string name)
        {
            GroupBox group = new GroupBox();
            group.Text = $"{name} {index}";
            group.Width = 180;
            group.Height = 50;

            // Описание
            Label lblDesc = new Label() { Text = "Описание:", Left = 10, Top = 20, AutoSize = true };
            TextBox txtDesc = new TextBox() { Left = 70, Top = 18, Width = 100, Name = $"txtDesc_{index}" };
            
            // Добавляем элементы в группу
            group.Controls.Add(lblDesc);
            group.Controls.Add(txtDesc);

            return group;
        }

        private void DevicesForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _adminForm.Show();
        }

        private void tempCmbx_SelectedIndexChanged(object sender, EventArgs e)
        {
            tempFLP.Controls.Clear();
            for (int i=0; i<Convert.ToInt16(tempCmbx.SelectedItem); i++)
            {
                tempFLP.Controls.Add(CreateAnalogGroup(i+1, tempLb.Text));
            }
        }

        private void mqCmbx_SelectedIndexChanged(object sender, EventArgs e)
        {
            mqFLP.Controls.Clear();
            for (int i = 0; i < Convert.ToInt16(mqCmbx.SelectedItem); i++)
            {
                mqFLP.Controls.Add(CreateAnalogGroup(i+1, mqLb.Text));
            }
        }

        private void gerconCmbx_SelectedIndexChanged(object sender, EventArgs e)
        {
            gerconFLP.Controls.Clear();
            for (int i = 0; i < Convert.ToInt16(gerconCmbx.SelectedItem); i++)
            {
                gerconFLP.Controls.Add(CreateDigitalGroup(i + 1, gerconLb.Text));
            }
        }

        private void dvijCmbx_SelectedIndexChanged(object sender, EventArgs e)
        {
            dvijFLP.Controls.Clear();
            for (int i = 0; i < Convert.ToInt16(dvijCmbx.SelectedItem); i++)
            {
                dvijFLP.Controls.Add(CreateDigitalGroup(i + 1, dvijLb.Text));
            }
        }

        private void saveDeviceBtn_Click(object sender, EventArgs e)
        {
            // Сохраняем устройство и получаем его Id
            int deviceId = SaveDevice(nameDevice.Text, ipAddress.Text);

            using (var con = new SqliteConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
            {
                con.Open();

                // Сохраняем датчики для этого устройства
                SaveAnalogGroup(con, tempFLP, deviceId);   // Температура
                SaveAnalogGroup(con, mqFLP, deviceId);     // MQ
                SaveDigitalGroup(con, gerconFLP, deviceId);// Геркон
                SaveDigitalGroup(con, dvijFLP, deviceId);  // Движение
                SaveDigitalGroup(con, tungusFLP, deviceId);// Тунгус
            }

            MessageBox.Show("Данные сохранены!");
            this.Close();
        }

        private void tungusCmbx_SelectedIndexChanged(object sender, EventArgs e)
        {
            tungusFLP.Controls.Clear();
            for (int i = 0; i < Convert.ToInt16(tungusCmbx.SelectedItem); i++)
            {
                tungusFLP.Controls.Add(CreateDigitalGroup(i + 1, tungusLb.Text));
            }
        }
    }
}
