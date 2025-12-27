using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FireSecurity
{
    public partial class EditDeviceForm : Form
    {
        private DataTable sensorsTable;
        private int _deviceId;
        private string _connString;
        public EditDeviceForm(int deviceId, string deviceName, string ipAddress, string connString)
        {
            InitializeComponent();
            _deviceId = deviceId;
            _connString = connString;

            txtDeviceName.Text = deviceName;
            txtIpAddress.Text = ipAddress;

            LoadSensors();
        }
        private void LoadSensors()
        {
            using (var con = new SqliteConnection(_connString))
            {
                con.Open();
                string sql = "SELECT id, typeSensor, maxValue, description FROM Sensors WHERE deviceID = @deviceId";

                using (var cmd = new SqliteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@deviceId", _deviceId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        sensorsTable = new DataTable();
                        sensorsTable.Load(reader);

                        editDeviceGridView.DataSource = sensorsTable;

                        editDeviceGridView.Columns["id"].Visible = false;
                        editDeviceGridView.Columns["typeSensor"].HeaderText = "Датчик";
                        editDeviceGridView.Columns["maxValue"].HeaderText = "Порог";
                        editDeviceGridView.Columns["description"].HeaderText = "Описание";

                        editDeviceGridView.AllowUserToAddRows = true;
                        editDeviceGridView.AllowUserToDeleteRows = true;
                        editDeviceGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
            }
        }

        private void editDeviceSave_Click(object sender, EventArgs e)
        {
            using (var con = new SqliteConnection(_connString))
            {
                con.Open();
                using (var tr = con.BeginTransaction())
                {
                    // 1) Обновляем устройство
                    string sqlDevice = "UPDATE Devices SET deviceName = @name, ipAddress = @ip WHERE id = @id";
                    using (var cmd = new SqliteCommand(sqlDevice, con, tr))
                    {
                        cmd.Parameters.AddWithValue("@name", txtDeviceName.Text);
                        cmd.Parameters.AddWithValue("@ip", txtIpAddress.Text);
                        cmd.Parameters.AddWithValue("@id", _deviceId);
                        cmd.ExecuteNonQuery();
                    }

                    // 2) Сохраняем изменения по датчикам
                    foreach (DataRow row in sensorsTable.Rows)
                    {
                        if (row.RowState == DataRowState.Added)
                        {
                            string sqlInsert = @"INSERT INTO Sensors (deviceID, typeSensor, maxValue, description) 
                                         VALUES (@deviceId, @type, @maxVal, @desc)";
                            using (var cmd = new SqliteCommand(sqlInsert, con, tr))
                            {
                                cmd.Parameters.AddWithValue("@deviceId", _deviceId);
                                cmd.Parameters.AddWithValue("@type", row["typeSensor"]);
                                cmd.Parameters.AddWithValue("@maxVal", row["maxValue"] ?? 0);
                                cmd.Parameters.AddWithValue("@desc", row["description"] ?? "");
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (row.RowState == DataRowState.Modified)
                        {
                            string sqlUpdate = @"UPDATE Sensors 
                                         SET typeSensor=@type, maxValue=@maxVal, description=@desc 
                                         WHERE id=@id";
                            using (var cmd = new SqliteCommand(sqlUpdate, con, tr))
                            {
                                cmd.Parameters.AddWithValue("@id", row["id"]);
                                cmd.Parameters.AddWithValue("@type", row["typeSensor"]);
                                cmd.Parameters.AddWithValue("@maxVal", row["maxValue"] ?? 0);
                                cmd.Parameters.AddWithValue("@desc", row["description"] ?? "");
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (row.RowState == DataRowState.Deleted)
                        {
                            string sqlDelete = "DELETE FROM Sensors WHERE id=@id";
                            using (var cmd = new SqliteCommand(sqlDelete, con, tr))
                            {
                                cmd.Parameters.AddWithValue("@id", row["id", DataRowVersion.Original]);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    tr.Commit();
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
