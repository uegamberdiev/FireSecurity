using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using Microsoft.Data.Sqlite;
using System.Security.Cryptography;


namespace FireSecurity
{
    public partial class AdminForm : Form
    {
        private AuthForm _authForm;
        public string selectedUser, selectedStatus;
        public int selectedIndex = 0;
        public static string GenerateSalt(int length = 16)
        {
            byte[] saltBytes = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }
        public static string HashPassword(string password, string salt)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                string saltedPassword = password + salt;
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedPassword));
                return Convert.ToBase64String(hashBytes);
            }
        }
        public AdminForm(AuthForm authForm)
        {
            InitializeComponent();
            _authForm = authForm;
        }

        private void LoadDevices()
        {
            using (var con = new SqliteConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
            {
                con.Open();

                string sql = @"
                    SELECT 
                        d.id AS deviceID,
                        d.deviceName,
                        d.ipAddress,
                        s.typeSensor,
                        s.maxValue,
                        s.description
                    FROM Devices d
                    LEFT JOIN Sensors s ON s.deviceID = d.id
                    ORDER BY d.id, s.id";

                using (var cmd = new SqliteCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();

                    // создаем колонки вручную
                    dt.Columns.Add("П/П №", typeof(int));
                    dt.Columns.Add("deviceID", typeof(int));
                    dt.Columns.Add("deviceName", typeof(string));
                    dt.Columns.Add("ipAddress", typeof(string));
                    dt.Columns.Add("sensorType", typeof(string));
                    dt.Columns.Add("sensorMaxValue", typeof(decimal));
                    dt.Columns.Add("sensorDescription", typeof(string));

                    int counter = 1;
                    while (reader.Read())
                    {
                        DataRow row = dt.NewRow();
                        row["П/П №"] = counter++;
                        row["deviceID"] = reader.GetInt32(0);                     // d.id
                        row["deviceName"] = reader.GetString(1);                 // d.deviceName
                        row["ipAddress"] = reader.GetString(2);                  // d.ipAddress
                        row["sensorType"] = reader.IsDBNull(3) ? "" : reader.GetString(3);
                        row["sensorMaxValue"] = reader.IsDBNull(4) ? 0 : reader.GetDecimal(4);
                        row["sensorDescription"] = reader.IsDBNull(5) ? "" : reader.GetString(5);
                        dt.Rows.Add(row);
                    }

                    deviceDataGrid.DataSource = dt;

                    deviceDataGrid.Columns["deviceID"].Visible = false;
                    deviceDataGrid.Columns["П/П №"].DisplayIndex = 0;
                    deviceDataGrid.Columns["П/П №"].HeaderText = "П/П №";
                    deviceDataGrid.Columns["deviceName"].HeaderText = "Устройства";
                    deviceDataGrid.Columns["ipAddress"].HeaderText = "IP адрес";
                    deviceDataGrid.Columns["sensorType"].HeaderText = "Датчик";
                    deviceDataGrid.Columns["sensorMaxValue"].HeaderText = "Порог";
                    deviceDataGrid.Columns["sensorDescription"].HeaderText = "Описание";

                    SetupDataGridView(deviceDataGrid);
                }
            }
        }
        private bool DeleteDevice(int deviceId)
        {
            try
            {
                using (var con = new SqliteConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
                {
                    con.Open();

                    // включаем каскадное удаление
                    using (var cmdPragma = con.CreateCommand())
                    {
                        cmdPragma.CommandText = "PRAGMA foreign_keys = ON;";
                        cmdPragma.ExecuteNonQuery();
                    }

                    using (var cmd = con.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM Devices WHERE id = $id;";
                        cmd.Parameters.AddWithValue("$id", deviceId);

                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message);
                return false;
            }
        }
        private void SetupDataGridView(DataGridView dgv)
        {
            // Только для чтения (нельзя редактировать)
            dgv.ReadOnly = true;

            // Запрет изменения размеров строк и колонок
            dgv.AllowUserToResizeColumns = false;
            dgv.AllowUserToResizeRows = false;

            // Автоматический перенос текста в ячейках
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // Автоизменение высоты строк по содержимому
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Колонки растягиваются по ширине
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Запрет добавления и удаления строк пользователем
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;

            // Только выделение целой строки
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        }
        private void AdminForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _authForm.Show();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            TabPage tabPage = tabControl1.SelectedTab;
            selectedIndex = tabControl1.SelectedIndex;
            switch (selectedIndex)
            {
                case 0:
                    ipTxt.Text = ConfigurationManager.AppSettings["ServerIP"];
                    portTxt.Text = ConfigurationManager.AppSettings["ServerPort"];
                    timerTxt.Text = ConfigurationManager.AppSettings["AlarmTimerHours"];
                    passTungusTxt.Text = ConfigurationManager.AppSettings["passwordTungus"];
                    break;
                case 2:
                    userDataGrid.Rows.Clear();
                    using (SqliteConnection connection = new SqliteConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
                    {
                        connection.Open();
                        using (SqliteCommand command = connection.CreateCommand())
                        {
                            command.CommandText = "SELECT * FROM Users";
                            using (SqliteDataReader reader = command.ExecuteReader())
                            {
                                int index = 0;
                                while (reader.Read())
                                {
                                    index++;
                                    userDataGrid.Rows.Add(index.ToString(), reader.GetString(1), reader.GetString(4));
                                }
                            }
                        }
                    }
                    break;
                case 1:
                    LoadDevices();
                    break;
            }
        }

        private void AdminForm_Activated(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = selectedIndex;
            tabControl1_SelectedIndexChanged(sender, e);
        }

        private void addUserBtn_Click(object sender, EventArgs e)
        {
            titelLb.Text = "Добавление нового пользователя";
            userPl.Visible = true;
        }

        private void cancelUserBtn_Click(object sender, EventArgs e)
        {
            userPl.Visible = false;
            userNameTxt.Clear();
            passWordTxt.Clear();
        }

        private void saveUserBtn_Click(object sender, EventArgs e)
        {
            string salt = GenerateSalt();
            string hashedPassword = HashPassword(passWordTxt.Text, salt);

            using (SqliteConnection connection = new SqliteConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
            {
                connection.Open();

                var cmd = connection.CreateCommand();
                cmd.CommandText = "INSERT INTO users (username, passwordHash, salt, role) VALUES (@username, @passwordHash, @salt, @role)";
                cmd.Parameters.AddWithValue("@username", userNameTxt.Text);
                cmd.Parameters.AddWithValue("@passwordHash", hashedPassword);
                cmd.Parameters.AddWithValue("@salt", salt);
                cmd.Parameters.AddWithValue("@role", userStatusCb.SelectedItem.ToString());
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Данные успешно сохранены!");
            userPl.Visible = false;
            userNameTxt.Clear();
            passWordTxt.Clear();
        }

        private void addDeviceBtn_Click(object sender, EventArgs e)
        {
            DevicesForm devicesForm = new DevicesForm(this);
            devicesForm.Show();
            this.Hide();
        }

        private void deleteDeviceBtn_Click(object sender, EventArgs e)
        {
            if (deviceDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите устройство для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Берем deviceID даже если колонка скрыта
            int deviceId = Convert.ToInt32(deviceDataGrid.SelectedRows[0].Cells["deviceID"].Value);

            if (MessageBox.Show("Удалить выбранное устройство и все его датчики?",
                                "Подтверждение удаления",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            bool ok = DeleteDevice(deviceId);
            if (ok)
            {
                MessageBox.Show("Устройство удалено.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDevices();  // обновляем устройства
            }
            else
            {
                MessageBox.Show("Устройство с таким id не найдено.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void editDeviceBtn_Click(object sender, EventArgs e)
        {
            if (deviceDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите устройство для редактирования.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = deviceDataGrid.SelectedRows[0];

            // Берем id устройства (он у тебя скрыт в колонках!)
            int deviceId = Convert.ToInt32(row.Cells["deviceID"].Value);
            string deviceName = row.Cells["deviceName"].Value.ToString();
            string ipAddress = row.Cells["ipAddress"].Value.ToString();

            using (var form = new EditDeviceForm(deviceId, deviceName, ipAddress, ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadDevices(); // обновляем таблицу после сохранения
                }
            }
        }

        private void userDataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedUser = userDataGrid.CurrentRow.Cells[1].Value?.ToString();
            selectedStatus = userDataGrid.CurrentRow.Cells[2].Value?.ToString();
        }

        private void deleteUserBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить {selectedUser}?",
                "Внимание",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                using (SqliteConnection connection = new SqliteConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
                {
                    connection.Open();
                    var cmd = connection.CreateCommand();
                    cmd.CommandText = "DELETE FROM Users WHERE username=@username AND role=@role";
                    cmd.Parameters.AddWithValue("@username", selectedUser);
                    cmd.Parameters.AddWithValue("@role", selectedStatus);
                    cmd.ExecuteNonQuery();
                }
                tabControl1.SelectedIndex = selectedIndex;
                tabControl1_SelectedIndexChanged(sender, e);
            }
        }

        private void saveConfigBtn_Click(object sender, EventArgs e)
        {
            // Получаем текущую конфигурацию
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            // Устанавливаем новое значение для ключа
            config.AppSettings.Settings["ServerIP"].Value = ipTxt.Text;
            config.AppSettings.Settings["ServerPort"].Value = portTxt.Text;
            config.AppSettings.Settings["AlarmTimerHours"].Value = timerTxt.Text;
            config.AppSettings.Settings["passwordTungus"].Value = passTungusTxt.Text;

            // Сохраняем изменения в файле конфигурации
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");

            MessageBox.Show("Параметры успешно сохранены!");
        }
    }
}
