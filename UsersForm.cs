using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FireSecurity
{
    public partial class UsersForm : Form
    {
        private AuthForm _authForm;
        private TcpListener tcpServer;
        private CancellationTokenSource cts;
        private ListBox chatLbx;
        private SoundPlayer alarmPlayer = new SoundPlayer("Alarm.wav");
        private List<Device> devices = new List<Device>();

        // Словарь для хранения подключенных клиентов (DeviceName -> TcpClient)
        private Dictionary<string, TcpClient> connectedClients = new Dictionary<string, TcpClient>();

        // Храним время последнего отклика каждого устройства
        private readonly Dictionary<string, DateTime> lastPingTime = new Dictionary<string, DateTime>();

        // Храним статус (true = online, false = offline)
        private readonly Dictionary<string, bool> deviceOnlineStatus = new Dictionary<string, bool>();

        // Объект для блокировки потоков при работе со словарем
        private object clientsLock = new object();

        //public bool flag=false;
        public enum LogEventType
        {
            SYSTEM,
            ALARM,
            RESET,
            COMMAND,
            SENSOR,
            SECURITY
        }

        public class Device
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string IP { get; set; }
            public List<Sensor> Sensors { get; set; }
            public bool AlarmActive { get; set; }
            //public System.Threading.Timer AlarmTimer { get; set; }
            public Button ResetButton { get; set; }
        }

        public class Sensor
        {
            public int Id { get; set; }
            public string Type { get; set; }
            public double MaxValue { get; set; }
            public string Description { get; set; }
            public double CurrentValue { get; set; }
            public Control Card { get; set; } // Changed from Panel to Control
            public Label ValueLabel { get; set; }
        }

        public UsersForm(AuthForm authForm)
        {
            InitializeComponent();
            _authForm = authForm;
        }

        private void UsersForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopTcpServer();
            _authForm.Show();
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            InitializeDeviceTabs();
            InitializeLogChat();
            StartTcpServer();
        }

        // ------------------------- UI -------------------------
        private void InitializeDeviceTabs()
        {
            clientTabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                DrawMode = TabDrawMode.OwnerDrawFixed,
                Multiline = false,
                SizeMode = TabSizeMode.Normal,
                ItemSize = new Size(0, 35)
            };
            clientTabControl.DrawItem += ClientTabControl_DrawItem;
            Controls.Add(clientTabControl);

            LoadDevicesFromDb();
        }

        private void InitializeLogChat()
        {
            chatLbx = new ListBox
            {
                Dock = DockStyle.Right,
                Width = 277,
                Font = new Font("Consolas", 9), // Уменьшаем шрифт для лучшего переноса
                BackColor = Color.Black,
                ForeColor = Color.LightGray,
                DrawMode = DrawMode.OwnerDrawVariable, // Меняем на Variable для разной высоты строк
                HorizontalScrollbar = false // Отключаем горизонтальную прокрутку
            };

            chatLbx.MeasureItem += LogChat_MeasureItem;
            chatLbx.DrawItem += LogChat_DrawItem;

            Controls.Add(chatLbx);
        }
        private void LogChat_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            if (e.Index < 0) return;

            string text = chatLbx.Items[e.Index].ToString();

            // Рассчитываем высоту текста с учетом переноса
            TextFormatFlags flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl;
            Size textSize = TextRenderer.MeasureText(e.Graphics, text, chatLbx.Font,
                                                    new Size(chatLbx.Width - 20, int.MaxValue), flags);

            e.ItemHeight = textSize.Height + 4; // Добавляем небольшой отступ
        }

        private void LogChat_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            string text = chatLbx.Items[e.Index].ToString();
            Color color = Color.LightGray;

            if (text.Contains("[SYSTEM]")) color = Color.Cyan;
            else if (text.Contains("Превышен порог") || text.Contains("Тревога")) color = Color.Red;
            else if (text.Contains("Сброшена") || text.Contains("Успешно")) color = Color.Lime;
            else if (text.Contains("Клиент")) color = Color.Orange;

            e.DrawBackground();

            // Используем TextRenderer для правильного переноса текста
            TextFormatFlags flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl |
                                   TextFormatFlags.VerticalCenter | TextFormatFlags.Left;

            Rectangle textBounds = e.Bounds;
            textBounds.Inflate(-2, 0); // Добавляем небольшие отступы

            TextRenderer.DrawText(e.Graphics, text, e.Font, textBounds, color, flags);

            e.DrawFocusRectangle();
        }

        // ------------------------- БД -------------------------
        private void LoadDevicesFromDb()
        {
            using var connection = new SqliteConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT id, deviceName, ipAddress FROM devices";
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var device = new Device
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    IP = reader.GetString(2),
                    Sensors = new List<Sensor>()
                };

                LoadSensors(connection, device);
                devices.Add(device);

                deviceOnlineStatus[device.Name] = false;
                var tabPage = new TabPage(device.Name) { Tag = device };

                // Создаем главный контейнер с вертикальным layout
                TableLayoutPanel mainLayout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    RowCount = 2,
                    ColumnCount = 1
                };
                mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50)); // Кнопка сброса
                mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Датчики

                tabPage.Controls.Add(mainLayout);

                // Кнопка сброса на всю ширину
                Button resetButton = new Button
                {
                    Text = "Сброс тревоги",
                    Dock = DockStyle.Fill,
                    Margin = new Padding(5),
                    BackColor = Color.LightGray,
                    Font = new Font("Arial", 10, FontStyle.Bold)
                };
                resetButton.Click += (s, e) => ResetAlarm(device);
                device.ResetButton = resetButton;

                mainLayout.Controls.Add(resetButton, 0, 0);

                // Контейнер для датчиков
                FlowLayoutPanel flow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    WrapContents = true
                };
                mainLayout.Controls.Add(flow, 0, 1);

                foreach (var sensor in device.Sensors)
                {
                    Control card;

                    // Для тунгуса создаем кнопку, для остальных - карточку (Panel)
                    if (sensor.Type.ToLower().Contains("тунгус"))
                    {
                        var button = new Button
                        {
                            Width = 200,
                            Height = 100,
                            BackColor = SystemColors.Control,
                            FlatStyle = FlatStyle.Flat,
                            TextAlign = ContentAlignment.MiddleCenter,
                            Tag = sensor,
                            Font = new Font("Arial", 10, FontStyle.Bold)
                        };

                        // Устанавливаем текст кнопки
                        button.Text = $"{sensor.Type}";

                        // Добавляем обработчик клика для тунгуса
                        button.Click += (s, e) => TungusButton_Click(sensor, device);

                        card = button;

                        // Для кнопки не добавляем дополнительные контролы
                        flow.Controls.Add(card);
                        sensor.Card = card;
                        sensor.ValueLabel = null; // Для кнопки не используем Label
                    }
                    else
                    {
                        var panel = new Panel
                        {
                            Width = 200,
                            Height = 100,
                            BackColor = SystemColors.Control,
                            BorderStyle = BorderStyle.FixedSingle,
                            Tag = sensor
                        };

                        // Элементы только для карточек (не для кнопок)
                        Label nameSensor = new Label
                        {
                            Text = $"{sensor.Type}",
                            Dock = DockStyle.Top,
                            TextAlign = ContentAlignment.MiddleCenter,
                            Height = 20
                        };

                        Label description = new Label
                        {
                            Text = $"{sensor.Description}",
                            Dock = DockStyle.Top,
                            TextAlign = ContentAlignment.MiddleCenter,
                            Height = 20
                        };

                        Label maxVal = new Label
                        {
                            Text = $"Порог {sensor.MaxValue}",
                            Dock = DockStyle.Top,
                            TextAlign = ContentAlignment.MiddleCenter,
                            Height = 20
                        };

                        Label val = new Label
                        {
                            Text = "—",
                            Dock = DockStyle.Fill,
                            Font = new Font("Arial", 16, FontStyle.Bold),
                            TextAlign = ContentAlignment.MiddleCenter,
                            ForeColor = Color.Blue
                        };

                        panel.Controls.Add(maxVal);
                        panel.Controls.Add(val);
                        panel.Controls.Add(description);
                        panel.Controls.Add(nameSensor);

                        flow.Controls.Add(panel);
                        card = panel;
                        sensor.Card = card;
                        sensor.ValueLabel = val;
                    }
                }

                clientTabControl.TabPages.Add(tabPage);
            }
        }

        private void TungusButton_Click(Sensor sensor, Device device)
        {
            // Извлекаем номер тунгуса из названия датчика
            string sensorName = sensor.Type;
            string tungusNumber = ExtractTungusNumber(sensorName);

            if (!string.IsNullOrEmpty(tungusNumber))
            {
                // === Ввод PIN-кода ===
                string inputPin = Microsoft.VisualBasic.Interaction.InputBox(
                    "Введите PIN-код для выполнения операции:",
                    "Подтверждение действия",
                    ""
                );

                // Проверяем PIN
                string correctPin = ConfigurationManager.AppSettings["passwordTungus"];

                if (inputPin == correctPin)
                {
                    SendTungusCommand(device, tungusNumber);
                }
                else if (string.IsNullOrEmpty(inputPin))
                {
                    //MessageBox.Show("Операция отменена пользователем.", "Отмена", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //LogEvent(device.Name, "Операция отменена пользователем!");
                    LogEvent(
                        LogEventType.SECURITY,
                        device.Name,
                        "Операция отменена пользователем",
                        "PIN dialog"
                    );
                }
                else
                {
                    MessageBox.Show("Неверный PIN-код!", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //LogEvent(device.Name, "Неверный PIN-код! Ошибка доступа");
                    LogEvent(
                        LogEventType.SECURITY,
                        device.Name,
                        "Неверный PIN-код",
                        "PIN dialog"
                    );
                }

                //SendTungusCommand(device, tungusNumber);
            }
            else
            {
                //LogEvent(device.Name, $"Не удалось определить номер тунгуса из: {sensorName}");
                LogEvent(
                    LogEventType.SYSTEM,
                    device.Name,
                    $"Не удалось определить номер тунгуса",
                    $"SensorName: {sensorName}"
                );
            }
        }
        private string ExtractTungusNumber(string sensorName)
        {
            // Извлекаем номер из названия типа датчика
            // Пример: "Тунгус 1" -> "1", "Тунгус 2" -> "2"
            var match = System.Text.RegularExpressions.Regex.Match(sensorName, @"\d+");
            return match.Success ? match.Value : null;
        }

        private void LoadSensors(SqliteConnection conn, Device device)
        {
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id, typeSensor, maxValue, description FROM sensors WHERE deviceId = $id";
            cmd.Parameters.AddWithValue("$id", device.Id);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                device.Sensors.Add(new Sensor
                {
                    Id = reader.GetInt32(0),
                    Type = reader.GetString(1),
                    MaxValue = reader.GetDouble(2),
                    Description = reader.IsDBNull(3) ? "" : reader.GetString(3)
                });
            }
        }

        // ------------------------- TCP сервер -------------------------
        private void StartTcpServer()
        {
            string ip = ConfigurationManager.AppSettings["ServerIP"];
            int port = int.Parse(ConfigurationManager.AppSettings["ServerPort"]);

            tcpServer = new TcpListener(IPAddress.Parse(ip), port);
            tcpServer.Start();
            cts = new CancellationTokenSource();

            //LogEvent("SYSTEM", $"Сервер запущен {ip}:{port}");
            LogEvent(LogEventType.SYSTEM, "Сервер запущен", "TCP Server");

            Task.Run(async () =>
            {
                while (!cts.Token.IsCancellationRequested)
                {
                    try
                    {
                        var client = await tcpServer.AcceptTcpClientAsync();
                        // включаем KeepAlive на уровне сокета для более быстрой детекции разрывов
                        try
                        {
                            client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
                        }
                        catch { /* не критично */ }

                        _ = Task.Run(() => HandleClient(client)); // не ждем
                    }
                    catch (ObjectDisposedException) { break; } // остановка сервера
                    catch (Exception ex)
                    {
                        //LogEvent("SYSTEM", $"Ошибка Accept: {ex.Message}");
                        LogEvent(
                            LogEventType.SYSTEM,                            
                            $"Ошибка Accept",
                            ex.Message
                        );
                        await Task.Delay(1000);
                    }
                }
            }, cts.Token);

            StartHeartbeat();
        }

        private void StopTcpServer()
        {
            try
            {
                cts?.Cancel();

                // закроем всех подключенных клиентов аккуратно
                lock (clientsLock)
                {
                    foreach (var kv in connectedClients.Values)
                    {
                        try { kv.Close(); kv.Dispose(); } catch { }
                    }
                    connectedClients.Clear();
                }

                tcpServer?.Stop();
                //LogEvent("SYSTEM", "Сервер остановлен");
                LogEvent(
                    LogEventType.SYSTEM,                    
                    "Сервер остановлен",
                    "TCP Server"
                );
            }
            catch (Exception ex)
            {
                //LogEvent("SYSTEM", $"Ошибка при остановке сервера: {ex.Message}");
                LogEvent(
                    LogEventType.SYSTEM,                    
                    "Ошибка при остановке сервера",
                    ex.Message
                );
            }
        }
        private async void StartHeartbeat()
        {
            while (!cts.IsCancellationRequested)
            {
                try
                {
                    List<string> toRemove = new List<string>();

                    lock (clientsLock)
                    {
                        foreach (var kvp in connectedClients)
                        {
                            string deviceName = kvp.Key;
                            TcpClient client = kvp.Value;

                            // если давно не было ответа — помечаем как отключённое
                            if (lastPingTime.ContainsKey(deviceName))
                            {
                                if ((DateTime.Now - lastPingTime[deviceName]).TotalSeconds > 10)
                                {
                                    toRemove.Add(deviceName);
                                }
                            }
                            else
                            {
                                // если никогда не отвечал — ждём 10 сек, потом удалим
                                lastPingTime[deviceName] = DateTime.Now;
                            }
                        }

                        // удалить мёртвых
                        foreach (var d in toRemove)
                        {
                            try
                            {
                                connectedClients[d]?.Close();
                                connectedClients[d]?.Dispose();
                            }
                            catch { }
                            connectedClients.Remove(d);
                            lastPingTime.Remove(d);
                            //LogEvent("SYSTEM", $"Устройство {d} потеряло связь (нет ответа на ping)");
                            LogEvent(
                                LogEventType.SYSTEM,                                
                                $"Устройство потеряло связь",
                                $"Device: {d} | ping timeout"
                            );
                        }
                    }

                    // отправляем ping всем клиентам
                    lock (clientsLock)
                    {
                        foreach (var kvp in connectedClients)
                        {
                            try
                            {
                                NetworkStream ns = kvp.Value.GetStream();
                                if (ns.CanWrite)
                                {
                                    byte[] data = Encoding.UTF8.GetBytes("PING\n");
                                    ns.Write(data, 0, data.Length);
                                }
                            }
                            catch { /* проигнорировать временные ошибки */ }
                        }
                    }
                }
                catch (Exception ex)
                {
                    //LogEvent("SYSTEM", $"Ошибка heartbeat: {ex.Message}");
                    LogEvent(
                        LogEventType.SYSTEM,                        
                        "Ошибка heartbeat",
                        ex.Message
                    );
                }

                await Task.Delay(5000); // проверка каждые 5 сек
            }
        }

        private async Task HandleClient(TcpClient client)
        {
            string clientIp = ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString();
            //LogEvent("SYSTEM", $"Клиент подключился: {clientIp}");
            LogEvent(
                LogEventType.SYSTEM,                
                $"Клиент подключился",
                $"IP: {clientIp}"
            );

            NetworkStream stream = null;
            var sb = new StringBuilder();
            string deviceName = null;

            try
            {
                stream = client.GetStream();
                var buffer = new byte[1024];

                while (client.Connected && !cts.Token.IsCancellationRequested)
                {
                    int bytesRead = 0;
                    try
                    {
                        // асинхронное чтение (не блокирующее навсегда)
                        var readTask = stream.ReadAsync(buffer, 0, buffer.Length, cts.Token);
                        bytesRead = await readTask;
                    }
                    catch (OperationCanceledException) { break; }
                    catch (Exception ex)
                    {
                        //LogEvent("SYSTEM", $"Ошибка чтения из потока: {ex.Message}");
                        LogEvent(
                            LogEventType.SYSTEM,                            
                            "Ошибка чтения из потока",
                            ex.Message
                        );
                        break;
                    }

                    if (bytesRead == 0)
                    {
                        // удалён конец потока — клиент отключился
                        break;
                    }

                    // добавляем в буфер и извлекаем строки по '\n'
                    string chunk = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    sb.Append(chunk);

                    string all = sb.ToString();
                    int newlineIndex;
                    while ((newlineIndex = all.IndexOf('\n')) >= 0)
                    {
                        string line = all.Substring(0, newlineIndex).Trim('\r', '\n');
                        all = all.Substring(newlineIndex + 1);

                        if (string.IsNullOrWhiteSpace(line)) continue;

                        if (line.Trim().ToUpper() == "PONG")
                        {
                            // Обновляем время последнего отклика
                            if (!string.IsNullOrEmpty(deviceName))
                            {
                                lock (clientsLock)
                                {
                                    lastPingTime[deviceName] = DateTime.Now;
                                }
                            }
                            continue; // не обрабатываем как JSON
                        }

                        // парсим JSON и регистрируем клиента по deviceName
                        try
                        {
                            var obj = JObject.Parse(line);
                            string parsedName = obj["deviceName"]?.ToString();
                            if (!string.IsNullOrEmpty(parsedName))
                            {
                                deviceName = parsedName;
                                bool newlyConnected = false;
                                lock (clientsLock)
                                {
                                    // Если клиента нет — добавляем и считаем новое подключение
                                    if (!connectedClients.ContainsKey(deviceName))
                                    {
                                        connectedClients.Add(deviceName, client);
                                        newlyConnected = true;
                                        lastPingTime[deviceName] = DateTime.Now;
                                    }
                                    else
                                    {
                                        // Если уже есть — просто обновляем ссылку, но без логирования
                                        connectedClients[deviceName] = client;
                                    }
                                }
                                // Логируем только при первом подключении
                                if (newlyConnected)
                                {
                                    //LogEvent("SYSTEM", $"Клиент зарегистрирован: {deviceName}");
                                    LogEvent(
                                        LogEventType.SYSTEM,                                        
                                        $"Клиент зарегистрирован",
                                        $"Device: {deviceName} | IP: {clientIp}"
                                    );
                                    UpdateDeviceTabColor(deviceName, true); // 🟢 теперь таб зеленый
                                }
                                //LogEvent("SYSTEM", $"Клиент зарегистрирован: {deviceName}");
                            }

                            // Обрабатываем данные (вне блокировки)
                            ProcessSensorData(line);
                        }
                        catch (Exception ex)
                        {
                            //LogEvent("SYSTEM", $"Ошибка парсинга/обработки строки: {ex.Message}");
                            LogEvent(
                                LogEventType.SYSTEM,
                                "Ошибка парсинга/обработки строки",
                                ex.Message
                            );
                        }
                    }

                    // сохраняем остаток
                    sb.Clear();
                    sb.Append(all);
                }
            }
            catch (Exception ex)
            {
                //LogEvent("SYSTEM", $"HandleClient исключение: {ex.Message}");
                LogEvent(
                    LogEventType.SYSTEM,
                    "HandleClient исключение",
                    ex.Message
                );
            }
            finally
            {
                // Удаляем клиента при отключении
                if (!string.IsNullOrEmpty(deviceName))
                {
                    lock (clientsLock)
                    {
                        if (connectedClients.ContainsKey(deviceName) && connectedClients[deviceName] == client)
                        {
                            connectedClients.Remove(deviceName);
                            UpdateDeviceTabColor(deviceName, false); // 🔴 теперь таб красный
                        }
                    }
                }
                UpdateDeviceTabColor(deviceName, false); // 🔴 теперь таб красный
                try { stream?.Close(); } catch { }
                try { client?.Close(); client?.Dispose(); } catch { }

                //LogEvent("SYSTEM", $"Клиент отключился: {deviceName}");
                LogEvent(
                    LogEventType.SYSTEM,
                    $"Клиент отключился",
                    $"Device: {deviceName} | IP: {clientIp}"
                );
            }
        }

        // ------------------------- Обработка JSON -------------------------
        private void ProcessSensorData(string json)
        {
            try
            {
                var obj = JObject.Parse(json);

                string deviceName = obj["deviceName"]?.ToString();

                if (string.IsNullOrEmpty(deviceName))
                {
                    //LogEvent("SYSTEM", "JSON не содержит deviceName");
                    LogEvent(
                        LogEventType.SYSTEM,
                        "JSON не содержит deviceName",
                        $"JSON: {json}"
                    );
                    return;
                }

                var device = devices.FirstOrDefault(d => d.Name == deviceName);
                if (device == null)
                {
                    //LogEvent("SYSTEM", $"Устройство не найдено: {deviceName}");
                    LogEvent(
                        LogEventType.SYSTEM,
                        "Устройство не найдено",
                        $"Device: {deviceName}"
                    );
                    return;
                }

                //LogEvent("DEBUG", $"Обработка данных для: {deviceName}");

                // Проходим по всем свойствам JSON кроме служебных
                foreach (var property in obj.Properties())
                {
                    string sensorName = property.Name;

                    // Пропускаем служебные поля
                    if (sensorName == "deviceName" || sensorName == "ipAddress")
                        continue;

                    // Ищем датчик по имени в устройстве
                    var sensor = device.Sensors.FirstOrDefault(s => s.Type == sensorName);
                    if (sensor == null)
                    {
                        //LogEvent("DEBUG", $"Датчик не найден: {sensorName}");
                        LogEvent(
                            LogEventType.SENSOR,
                            device.Name,
                            "Датчик не найден",
                            sensorName
                        );
                        continue;
                    }

                    try
                    {
                        double value = property.Value.ToObject<double>();
                        sensor.CurrentValue = value;
                        UpdateSensorUI(sensor, device, value);

                        if (value > sensor.MaxValue && !device.AlarmActive)
                        {
                            device.AlarmActive = true;
                            //StartDeviceAlarmTimer(device);
                            //LogEvent(device.Name, $"Превышен порог: {sensor.Type}, значение {value}");
                            LogEvent(LogEventType.ALARM, device.Name, $"Превышен порог", $"Sensor: {sensor.Type} | Value: {value:F2} | Max: {sensor.MaxValue}");
                            alarmPlayer.PlayLooping();
                        }
                    }
                    catch (Exception ex)
                    {
                        //LogEvent("SYSTEM", $"Ошибка обработки датчика {sensorName}: {ex.Message}");
                        LogEvent(
                            LogEventType.SYSTEM,
                            device.Name,
                            $"Ошибка обработки датчика {sensorName}",
                            ex.Message
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                //LogEvent("SYSTEM", $"Ошибка обработки JSON: {ex.Message}");
                LogEvent(
                    LogEventType.SYSTEM,
                    "Ошибка обработки JSON",
                    ex.Message
                );
            }
        }

        private void UpdateSensorUI(Sensor sensor, Device device, double value)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateSensorUI(sensor, device, value)));
                return;
            }

            // Для тунгуса (кнопки) обновляем текст кнопки
            if (sensor.Type.ToLower().Contains("тунгус"))
            {
                var button = (Button)sensor.Card;
                button.Text = $"{sensor.Type}";

                if (value > sensor.MaxValue)
                {
                    button.BackColor = Color.Red;
                    button.ForeColor = Color.White;
                }
                else
                {
                    if (!device.AlarmActive)
                    {
                        button.BackColor = SystemColors.Control;
                        button.ForeColor = SystemColors.ControlText;
                    }
                }
            }
            else // Для обычных датчиков (панелей)
            {
                if (sensor.ValueLabel != null)
                {
                    sensor.ValueLabel.Text = value.ToString("F1");
                }

                if (value > sensor.MaxValue)
                {
                    sensor.Card.BackColor = Color.Red;

                    // Меняем цвет текста на белый для лучшей читаемости
                    foreach (Control control in sensor.Card.Controls)
                    {
                        if (control is Label label)
                            label.ForeColor = Color.White;
                    }
                }
                else
                {
                    if (!device.AlarmActive)
                    {
                        sensor.Card.BackColor = SystemColors.Control;

                        // Возвращаем стандартные цвета текста
                        foreach (Control control in sensor.Card.Controls)
                        {
                            if (control is Label label)
                            {
                                if (label == sensor.ValueLabel)
                                    label.ForeColor = Color.Blue;
                                else
                                    label.ForeColor = SystemColors.ControlText;
                            }
                        }
                    }
                }
            }
        }
        private async void CheckDeviceConnections()
        {
            List<string> disconnected = new List<string>();

            lock (clientsLock)
            {
                foreach (var kvp in connectedClients)
                {
                    string deviceName = kvp.Key;
                    TcpClient client = kvp.Value;

                    bool alive = false;
                    try
                    {
                        if (client != null && client.Client != null && client.Connected)
                        {
                            // Быстрая проверка — есть ли данные для чтения и жив ли сокет
                            bool readReady = client.Client.Poll(1_000, SelectMode.SelectRead);
                            bool noData = client.Client.Available == 0;

                            if (readReady && noData)
                            {
                                // Клиент закрыл соединение
                                alive = false;
                            }
                            else
                            {
                                alive = true;
                            }
                        }
                    }
                    catch
                    {
                        alive = false;
                    }

                    if (!alive)
                    {
                        disconnected.Add(deviceName);
                    }
                }

                foreach (var d in disconnected)
                {
                    try
                    {
                        connectedClients[d]?.Close();
                        connectedClients[d]?.Dispose();
                    }
                    catch { }
                    connectedClients.Remove(d);
                    //LogEvent("SYSTEM", $"❌ Клиент {d} потерял связь и был удалён");
                    LogEvent(
                        LogEventType.SYSTEM,
                        $"Клиент потерял связь и был удалён",
                        $"Device: {d} | connection lost"
                    );
                    UpdateDeviceTabColor(d, false);
                }
            }

            // Проверяем каждые 5 секунды
            await Task.Delay(5000);
            if (!cts.IsCancellationRequested)
                CheckDeviceConnections(); // рекурсивный перезапуск проверки
        }
        // ------------------------- Тревога -------------------------
        /*private void StartDeviceAlarmTimer(Device device)
        {
            int hours = int.Parse(ConfigurationManager.AppSettings["AlarmTimerHours"]);
            int ms = hours * 60 * 60 * 1000;

            device.AlarmTimer?.Dispose();

            device.AlarmTimer = new System.Threading.Timer(_ =>
            {
                if (device.AlarmActive)
                {
                    // Проверяем подключение перед отправкой
                    CheckDeviceConnections();
                    SendTungusCommand(device);
                    //flag = true;
                }
            }, null, ms, Timeout.Infinite);

            LogEvent(device.Name, $"Запущен таймер тревоги на {hours} ч.");
        }*/

        private void SendTungusCommand(Device device, string tungusNumber = null)
        {
            try
            {
                TcpClient client = null;

                lock (clientsLock)
                {
                    if (connectedClients.ContainsKey(device.Name))
                        client = connectedClients[device.Name];
                }

                if (client == null || !client.Connected)
                {
                    //LogEvent(device.Name, $"Нет активного подключения от устройства {device.Name}");
                    LogEvent(
                        LogEventType.SYSTEM,
                        device.Name,
                        "Нет активного подключения от устройства",
                        "SendTungusCommand"
                    );
                    return;
                }

                NetworkStream stream = null;
                try
                {
                    stream = client.GetStream();
                    if (!stream.CanWrite)
                    {
                        //LogEvent(device.Name, "Stream нельзя записать.");
                        LogEvent(
                            LogEventType.SYSTEM,
                            device.Name,
                            "Stream недоступен для записи",
                            "SendTungusCommand"
                        );
                        throw new InvalidOperationException("Stream not writable");
                    }

                    string command;
                    if (!string.IsNullOrEmpty(tungusNumber))
                        command = $"START_TUNGUS_{tungusNumber}\n";
                    else
                        command = "START_TUNGUS\n";

                    /*if (flag)
                    {
                        command = "START_TUNGUS_ALL\n";
                        flag = false;
                    }*/

                    byte[] data = Encoding.UTF8.GetBytes(command);
                    // асинхронная отправка
                    stream.Write(data, 0, data.Length);
                    stream.Flush();

                    //LogEvent(device.Name, $"Команда {command.Trim()} отправлена устройству");
                    LogEvent(
                        LogEventType.COMMAND,
                        device.Name,
                        $"Отправлена команда {command.Trim()}",
                        "Manual Tungus Button"
                    );

                    // Небольшая попытка чтения ответа, если есть доступные данные
                    if (stream.DataAvailable)
                    {
                        byte[] buf = new byte[1024];
                        int read = stream.Read(buf, 0, buf.Length);
                        if (read > 0)
                        {
                            string resp = Encoding.UTF8.GetString(buf, 0, read);
                            //LogEvent(device.Name, $"Ответ от Arduino: {resp.Trim()}");
                            LogEvent(
                                LogEventType.COMMAND,
                                device.Name,
                                $"Ответ от Arduino: {resp.Trim()}",
                                "Manual Tungus Button"
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    //LogEvent(device.Name, $"Ошибка отправки команды: {ex.Message}");
                    LogEvent(
                        LogEventType.SYSTEM,
                        device.Name,
                        "Ошибка отправки команды",
                        ex.Message
                    );
                    // удалим клиента
                    lock (clientsLock)
                    {
                        if (connectedClients.ContainsKey(device.Name) && connectedClients[device.Name] == client)
                        {
                            connectedClients.Remove(device.Name);
                        }
                    }
                    try { stream?.Close(); client?.Close(); client?.Dispose(); } catch { }
                }
            }
            catch (Exception ex)
            {
                //LogEvent(device.Name, $"SendTungusCommand общий catch: {ex.Message}");
                LogEvent(
                    LogEventType.SYSTEM,
                    device.Name,
                    "SendTungusCommand: критическая ошибка",
                    ex.Message
                 );
            }
        }

        private void ResetAlarm(Device device)
        {
            device.AlarmActive = false;
            //device.AlarmTimer?.Dispose();

            if (InvokeRequired)
            {
                Invoke(new Action(() => ResetAlarm(device)));
                return;
            }

            foreach (var sensor in device.Sensors)
            {
                if (sensor.Type.ToLower().Contains("тунгус"))
                {
                    var button = (Button)sensor.Card;
                    button.BackColor = SystemColors.Control;
                    button.ForeColor = SystemColors.ControlText;
                    button.Text = $"{sensor.Type}";
                }
                else
                {
                    sensor.Card.BackColor = SystemColors.Control;

                    // Возвращаем стандартные цвета текста
                    foreach (Control control in sensor.Card.Controls)
                    {
                        if (control is Label label)
                        {
                            if (label == sensor.ValueLabel)
                                label.ForeColor = Color.Blue;
                            else
                                label.ForeColor = SystemColors.ControlText;
                        }
                    }
                }
            }

            alarmPlayer.Stop();
            //LogEvent(device.Name, "Тревога сброшена диспетчером");
            LogEvent(LogEventType.RESET, device.Name, "Тревога сброшена диспетчером", "Manual reset button");
        }

        // ------------------------- Лог -------------------------
        /*private void LogEvent(string deviceName, string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => LogEvent(deviceName, message)));
                return;
            }

            string logMessage = $"{DateTime.Now:HH:mm:ss} [{deviceName}] {message}";
            chatLbx.Items.Insert(0, logMessage);

            if (chatLbx.Items.Count > 1000)
                chatLbx.Items.RemoveAt(chatLbx.Items.Count - 1);

            File.AppendAllText("logs.txt",
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {deviceName} | {message}\n");
        }*/

        private void LogEvent(
            LogEventType type,
            string deviceName,
            string message,
            string source = "",
            string operatorName = "DISPATCHER")
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                    LogEvent(type, deviceName, message, source, operatorName)));
                return;
            }

            string uiMessage =
                $"{DateTime.Now:HH:mm:ss} [{type}] [{deviceName}] {message}";

            chatLbx.Items.Insert(0, uiMessage);

            if (chatLbx.Items.Count > 1000)
                chatLbx.Items.RemoveAt(chatLbx.Items.Count - 1);

            string fileMessage =
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {type} | {deviceName} | {source} | {operatorName} | {message}";

            File.AppendAllText("logs.txt", fileMessage + Environment.NewLine);
        }

        //----------------------- Статус вкладки ---------------------------------
        private void UpdateDeviceTabColor(string deviceName, bool connected)
        {
            lock (clientsLock)
            {
                deviceOnlineStatus[deviceName] = connected;
            }

            // Обновляем отображение табов в UI-потоке
            if (InvokeRequired)
            {
                Invoke(new Action(() => clientTabControl.Invalidate()));
            }
            else
            {
                clientTabControl.Invalidate();
            }
        }

        // Обработчик рисования заголовков
        private void ClientTabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            var tc = sender as TabControl;
            var page = tc.TabPages[e.Index];
            string text = page.Text;

            // Определим имя устройства (удаляя возможные эмодзи в конце)
            string deviceName = text;
            // если у тебя текст формируется как "Name ✅" или "Name ❌", отделим:
            int emojiPos = text.LastIndexOf(' ');
            if (emojiPos > 0)
                deviceName = text.Substring(0, emojiPos);

            bool online = false;
            lock (clientsLock)
            {
                if (deviceOnlineStatus.ContainsKey(deviceName))
                    online = deviceOnlineStatus[deviceName];
            }

            // Задаём цвет фона заголовка
            Color back = online ? Color.LightGreen : Color.LightCoral;
            Color fore = Color.Black;

            // Рисуем фон
            e.Graphics.FillRectangle(new SolidBrush(back), e.Bounds);

            // Рисуем текст (центруем)
            RectangleF r = e.Bounds;
            StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            string caption = online ? $"{deviceName} ✅" : $"{deviceName} ❌";
            using (Font f = new Font(e.Font.FontFamily, e.Font.Size))
            {
                e.Graphics.DrawString(caption, f, new SolidBrush(fore), r, sf);
            }

            // Рисуем границу если выбран
            if (e.State.HasFlag(DrawItemState.Selected))
            {
                using (Pen p = new Pen(Color.DimGray, 2))
                {
                    e.Graphics.DrawRectangle(p, e.Bounds.X, e.Bounds.Y, e.Bounds.Width - 1, e.Bounds.Height - 1);
                }
            }
        }
    }
}