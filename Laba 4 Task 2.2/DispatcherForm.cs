using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace DispatcherGraph
{
    public partial class DispatcherForm : Form
    {
        // сервер
        private TcpListener? serverListener;
        private Thread? serverThread;
        private bool serverRunning = false;

        // данные для графиков
        private int dataCount = 0;
        private double lastTemperature = 0;
        private double lastPressure = 0;

        // синхронизация
        private readonly object dataLock = new object();

        public DispatcherForm()
        {
            InitializeComponent();
        }

        // инициализация графиков
        private void InitCharts()
        {
            // график температуры
            chartTemperature.Series.Clear();
            Series seriesTemp = new Series("Температура");
            seriesTemp.ChartType = SeriesChartType.Line;
            seriesTemp.Color = Color.Red;
            seriesTemp.BorderWidth = 2;
            seriesTemp.MarkerStyle = MarkerStyle.Circle;
            seriesTemp.MarkerSize = 5;
            seriesTemp.MarkerColor = Color.DarkRed;
            chartTemperature.Series.Add(seriesTemp);

            chartTemperature.ChartAreas[0].AxisX.Title = "Время (секунды)";
            chartTemperature.ChartAreas[0].AxisY.Title = "Температура (°C)";
            chartTemperature.ChartAreas[0].AxisY.Minimum = 0;
            chartTemperature.ChartAreas[0].AxisY.Maximum = 100;
            chartTemperature.ChartAreas[0].AxisY.Interval = 10;
            chartTemperature.Titles[0].Text = "График температуры";

            // график давления
            chartPressure.Series.Clear();
            Series seriesPress = new Series("Давление");
            seriesPress.ChartType = SeriesChartType.Line;
            seriesPress.Color = Color.Blue;
            seriesPress.BorderWidth = 2;
            seriesPress.MarkerStyle = MarkerStyle.Square;
            seriesPress.MarkerSize = 5;
            seriesPress.MarkerColor = Color.DarkBlue;
            chartPressure.Series.Add(seriesPress);

            chartPressure.ChartAreas[0].AxisX.Title = "Время (секунды)";
            chartPressure.ChartAreas[0].AxisY.Title = "Давление (атм)";
            chartPressure.ChartAreas[0].AxisY.Minimum = 0;
            chartPressure.ChartAreas[0].AxisY.Maximum = 6;
            chartPressure.ChartAreas[0].AxisY.Interval = 0.5;
            chartPressure.Titles[0].Text = "График давления";
        }

        // добавление точки на график
        private void AddDataPoint(double temperature, double pressure)
        {
            if (chartTemperature.InvokeRequired)
            {
                chartTemperature.Invoke(new Action(() => AddDataPoint(temperature, pressure)));
                return;
            }

            lock (dataLock)
            {
                dataCount++;

                // добавляем точку температуры
                chartTemperature.Series["Температура"].Points.AddXY(dataCount, temperature);
                chartPressure.Series["Давление"].Points.AddXY(dataCount, pressure);

                // ограничиваем количество отображаемых точек (последние 60)
                if (chartTemperature.Series["Температура"].Points.Count > 60)
                {
                    chartTemperature.Series["Температура"].Points.RemoveAt(0);
                    chartPressure.Series["Давление"].Points.RemoveAt(0);
                }

                // обновляем значения на панели
                lblTempValue.Text = $"{temperature:F2} °C";
                lblPressValue.Text = $"{pressure:F3} атм";

                // цветовая индикация
                if (temperature < 30)
                    lblTempValue.BackColor = Color.LightGreen;
                else if (temperature < 70)
                    lblTempValue.BackColor = Color.Yellow;
                else
                    lblTempValue.BackColor = Color.Red;

                if (pressure < 2)
                    lblPressValue.BackColor = Color.LightGreen;
                else if (pressure < 4)
                    lblPressValue.BackColor = Color.Yellow;
                else
                    lblPressValue.BackColor = Color.Red;

                // лог
                AddLog($"Получены данные: T={temperature:F2}°C, P={pressure:F3} атм");

                // проверка аварий
                if (temperature > 85)
                    AddLog($"Температура {temperature:F2}°C превышает 85°C!", Color.Red);
                if (pressure > 5.5)
                    AddLog($"Давление {pressure:F3} атм превышает 5.5 атм!", Color.Red);

                lastTemperature = temperature;
                lastPressure = pressure;
            }
        }

        // добавление сообщения в лог
        private void AddLog(string message, Color? color = null)
        {
            if (rtbLog.InvokeRequired)
            {
                rtbLog.Invoke(new Action(() => AddLog(message, color)));
                return;
            }

            string time = DateTime.Now.ToString("HH:mm:ss");
            if (color.HasValue)
                rtbLog.SelectionColor = color.Value;
            else
                rtbLog.SelectionColor = Color.Black;

            rtbLog.AppendText($"[{time}] {message}\n");
            rtbLog.ScrollToCaret();
            rtbLog.SelectionColor = Color.Black;
        }

        // запуск сервера
        private void StartServer()
        {
            if (serverRunning) return;

            serverRunning = true;
            serverThread = new Thread(ServerThreadFunc);
            serverThread.IsBackground = true;
            serverThread.Start();

            AddLog($"Сервер запущен на порту {txtPort.Text}", Color.Green);
            btnStart.Enabled = false;
            btnStop.Enabled = true;
        }

        // остановка сервера
        private void StopServer()
        {
            serverRunning = false;
            serverListener?.Stop();

            btnStart.Enabled = true;
            btnStop.Enabled = false;

            AddLog("Сервер остановлен", Color.Orange);
        }

        // поток сервера
        private void ServerThreadFunc()
        {
            try
            {
                int port = int.Parse(txtPort.Text);
                serverListener = new TcpListener(IPAddress.Any, port);
                serverListener.Start();

                while (serverRunning)
                {
                    if (serverListener.Pending())
                    {
                        TcpClient client = serverListener.AcceptTcpClient();
                        string clientIp = ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString();
                        AddLog($"Контроллер подключился [{clientIp}]", Color.Green);

                        NetworkStream stream = client.GetStream();
                        byte[] buffer = new byte[1024];

                        while (client.Connected && serverRunning)
                        {
                            if (stream.DataAvailable)
                            {
                                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                                string received = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                                string[] parts = received.Trim().Split('|');

                                if (parts.Length == 3)
                                {
                                    string time = parts[0];
                                    double temperature = double.Parse(parts[1]);
                                    double pressure = double.Parse(parts[2]);

                                    AddDataPoint(temperature, pressure);
                                }
                            }
                            Thread.Sleep(10);
                        }

                        AddLog($"Контроллер отключился [{clientIp}]", Color.Orange);
                        stream.Close();
                        client.Close();
                    }
                    Thread.Sleep(100);
                }
            }
            catch (Exception ex)
            {
                if (serverRunning)
                    AddLog($"Ошибка сервера: {ex.Message}", Color.Red);
            }
        }

        // очистка графиков
        private void ClearCharts()
        {
            lock (dataLock)
            {
                dataCount = 0;
                chartTemperature.Series["Температура"].Points.Clear();
                chartPressure.Series["Давление"].Points.Clear();
                AddLog("Графики очищены", Color.Gray);
            }
        }

        // обработчики кнопок
        private void BtnStart_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Введите корректный номер порта (1-65535)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            StartServer();
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            StopServer();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearCharts();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            StopServer();
            Application.Exit();
        }

        private void DispatcherForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopServer();
        }
    }
}