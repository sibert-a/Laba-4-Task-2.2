namespace DispatcherGraph
{
    partial class DispatcherForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }
        // загрузка формы - инициализация графиков
        private void DispatcherForm_Load(object sender, EventArgs e)
        {
            InitCharts();
        }
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();

            this.chartTemperature = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartPressure = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBoxControl = new System.Windows.Forms.GroupBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.groupBoxStatus = new System.Windows.Forms.GroupBox();
            this.lblTemp = new System.Windows.Forms.Label();
            this.lblTempValue = new System.Windows.Forms.Label();
            this.lblPress = new System.Windows.Forms.Label();
            this.lblPressValue = new System.Windows.Forms.Label();
            this.groupBoxLog = new System.Windows.Forms.GroupBox();
            this.rtbLog = new System.Windows.Forms.RichTextBox();

            ((System.ComponentModel.ISupportInitialize)(this.chartTemperature)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPressure)).BeginInit();
            this.groupBoxControl.SuspendLayout();
            this.groupBoxStatus.SuspendLayout();
            this.groupBoxLog.SuspendLayout();
            this.SuspendLayout();

            // chartTemperature
            chartArea1.Name = "ChartArea1";
            this.chartTemperature.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartTemperature.Legends.Add(legend1);
            this.chartTemperature.Location = new System.Drawing.Point(12, 12);
            this.chartTemperature.Name = "chartTemperature";
            this.chartTemperature.Size = new System.Drawing.Size(600, 250);
            this.chartTemperature.TabIndex = 0;
            this.chartTemperature.Text = "chartTemperature";
            title1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            title1.Name = "Title1";
            title1.Text = "График температуры";
            this.chartTemperature.Titles.Add(title1);

            // chartPressure
            chartArea2.Name = "ChartArea1";
            this.chartPressure.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartPressure.Legends.Add(legend2);
            this.chartPressure.Location = new System.Drawing.Point(12, 268);
            this.chartPressure.Name = "chartPressure";
            this.chartPressure.Size = new System.Drawing.Size(600, 250);
            this.chartPressure.TabIndex = 1;
            this.chartPressure.Text = "chartPressure";
            title2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            title2.Name = "Title1";
            title2.Text = "График давления";
            this.chartPressure.Titles.Add(title2);

            // groupBoxControl
            this.groupBoxControl.Controls.Add(this.lblPort);
            this.groupBoxControl.Controls.Add(this.txtPort);
            this.groupBoxControl.Controls.Add(this.btnStart);
            this.groupBoxControl.Controls.Add(this.btnStop);
            this.groupBoxControl.Controls.Add(this.btnClear);
            this.groupBoxControl.Controls.Add(this.btnExit);
            this.groupBoxControl.Location = new System.Drawing.Point(618, 12);
            this.groupBoxControl.Name = "groupBoxControl";
            this.groupBoxControl.Size = new System.Drawing.Size(250, 150);
            this.groupBoxControl.TabIndex = 2;
            this.groupBoxControl.TabStop = false;
            this.groupBoxControl.Text = "Управление";

            // lblPort
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(6, 25);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(35, 13);
            this.lblPort.TabIndex = 0;
            this.lblPort.Text = "Порт:";

            // txtPort
            this.txtPort.Location = new System.Drawing.Point(47, 22);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(100, 20);
            this.txtPort.TabIndex = 1;
            this.txtPort.Text = "8889";

            // btnStart
            this.btnStart.BackColor = System.Drawing.Color.LightGreen;
            this.btnStart.Location = new System.Drawing.Point(9, 55);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(110, 30);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "Запустить сервер";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.BtnStart_Click);

            // btnStop
            this.btnStop.BackColor = System.Drawing.Color.LightCoral;
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(125, 55);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(110, 30);
            this.btnStop.TabIndex = 3;
            this.btnStop.Text = "Остановить";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.BtnStop_Click);

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(9, 95);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(110, 30);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Очистить графики";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);

            // btnExit
            this.btnExit.BackColor = System.Drawing.Color.LightCoral;
            this.btnExit.Location = new System.Drawing.Point(125, 95);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(110, 30);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Выход";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.BtnExit_Click);

            // groupBoxStatus
            this.groupBoxStatus.Controls.Add(this.lblTemp);
            this.groupBoxStatus.Controls.Add(this.lblTempValue);
            this.groupBoxStatus.Controls.Add(this.lblPress);
            this.groupBoxStatus.Controls.Add(this.lblPressValue);
            this.groupBoxStatus.Location = new System.Drawing.Point(618, 168);
            this.groupBoxStatus.Name = "groupBoxStatus";
            this.groupBoxStatus.Size = new System.Drawing.Size(250, 80);
            this.groupBoxStatus.TabIndex = 3;
            this.groupBoxStatus.TabStop = false;
            this.groupBoxStatus.Text = "Текущие значения";

            // lblTemp
            this.lblTemp.AutoSize = true;
            this.lblTemp.Location = new System.Drawing.Point(10, 25);
            this.lblTemp.Name = "lblTemp";
            this.lblTemp.Size = new System.Drawing.Size(80, 13);
            this.lblTemp.TabIndex = 0;
            this.lblTemp.Text = "Температура:";

            // lblTempValue
            this.lblTempValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTempValue.Location = new System.Drawing.Point(96, 20);
            this.lblTempValue.Name = "lblTempValue";
            this.lblTempValue.Size = new System.Drawing.Size(140, 23);
            this.lblTempValue.TabIndex = 1;
            this.lblTempValue.Text = "--- °C";
            this.lblTempValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblPress
            this.lblPress.AutoSize = true;
            this.lblPress.Location = new System.Drawing.Point(10, 55);
            this.lblPress.Name = "lblPress";
            this.lblPress.Size = new System.Drawing.Size(56, 13);
            this.lblPress.TabIndex = 2;
            this.lblPress.Text = "Давление:";

            // lblPressValue
            this.lblPressValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPressValue.Location = new System.Drawing.Point(96, 50);
            this.lblPressValue.Name = "lblPressValue";
            this.lblPressValue.Size = new System.Drawing.Size(140, 23);
            this.lblPressValue.TabIndex = 3;
            this.lblPressValue.Text = "--- атм";
            this.lblPressValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // groupBoxLog
            this.groupBoxLog.Controls.Add(this.rtbLog);
            this.groupBoxLog.Location = new System.Drawing.Point(618, 254);
            this.groupBoxLog.Name = "groupBoxLog";
            this.groupBoxLog.Size = new System.Drawing.Size(250, 264);
            this.groupBoxLog.TabIndex = 4;
            this.groupBoxLog.TabStop = false;
            this.groupBoxLog.Text = "Журнал событий";

            // rtbLog
            this.rtbLog.BackColor = System.Drawing.Color.White;
            this.rtbLog.Font = new System.Drawing.Font("Consolas", 8.25F);
            this.rtbLog.Location = new System.Drawing.Point(6, 19);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new System.Drawing.Size(238, 239);
            this.rtbLog.TabIndex = 0;
            this.rtbLog.Text = "";

            // DispatcherForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 531);
            this.Controls.Add(this.groupBoxLog);
            this.Controls.Add(this.groupBoxStatus);
            this.Controls.Add(this.groupBoxControl);
            this.Controls.Add(this.chartPressure);
            this.Controls.Add(this.chartTemperature);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "DispatcherForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Пульт диспетчера - Графики температуры и давления";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DispatcherForm_FormClosing);
            this.Load += new System.EventHandler(this.DispatcherForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.chartTemperature)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPressure)).EndInit();
            this.groupBoxControl.ResumeLayout(false);
            this.groupBoxControl.PerformLayout();
            this.groupBoxStatus.ResumeLayout(false);
            this.groupBoxStatus.PerformLayout();
            this.groupBoxLog.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataVisualization.Charting.Chart chartTemperature;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPressure;
        private System.Windows.Forms.GroupBox groupBoxControl;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.GroupBox groupBoxStatus;
        private System.Windows.Forms.Label lblTemp;
        private System.Windows.Forms.Label lblTempValue;
        private System.Windows.Forms.Label lblPress;
        private System.Windows.Forms.Label lblPressValue;
        private System.Windows.Forms.GroupBox groupBoxLog;
        private System.Windows.Forms.RichTextBox rtbLog;
    }
}