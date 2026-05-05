namespace Algorithms3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label labelNmin;
        private System.Windows.Forms.Label labelNmax;
        private System.Windows.Forms.Label labelPoints;
        private System.Windows.Forms.TextBox textNmin;
        private System.Windows.Forms.TextBox textNmax;
        private System.Windows.Forms.TextBox textPoints;

        private System.Windows.Forms.RadioButton radioRandom;
        private System.Windows.Forms.RadioButton radioAscending;
        private System.Windows.Forms.RadioButton radioDescending;

        private System.Windows.Forms.Button btnSelection;
        private System.Windows.Forms.Button btnInsertion;
        private System.Windows.Forms.Button btnQuick;
        private System.Windows.Forms.Button btnHeap;
        private System.Windows.Forms.Button btnRadix;

        private System.Windows.Forms.Button btnRun; // КНОПКА ЗАПУСКА

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelRight = new System.Windows.Forms.Panel();
            this.panelBottom = new System.Windows.Forms.Panel();

            this.labelNmin = new System.Windows.Forms.Label();
            this.labelNmax = new System.Windows.Forms.Label();
            this.labelPoints = new System.Windows.Forms.Label();

            this.textNmin = new System.Windows.Forms.TextBox();
            this.textNmax = new System.Windows.Forms.TextBox();
            this.textPoints = new System.Windows.Forms.TextBox();

            this.radioRandom = new System.Windows.Forms.RadioButton();
            this.radioAscending = new System.Windows.Forms.RadioButton();
            this.radioDescending = new System.Windows.Forms.RadioButton();

            this.btnSelection = new System.Windows.Forms.Button();
            this.btnInsertion = new System.Windows.Forms.Button();
            this.btnQuick = new System.Windows.Forms.Button();
            this.btnHeap = new System.Windows.Forms.Button();
            this.btnRadix = new System.Windows.Forms.Button();

            this.btnRun = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.panelRight.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();

            // FORM
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Text = "Анализ алгоритмов сортировки";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // CHART
            this.chart1.Location = new System.Drawing.Point(10, 10);
            this.chart1.Size = new System.Drawing.Size(850, 600);
            this.chart1.ChartAreas.Add("Area1");
            this.chart1.ChartAreas["Area1"].AxisX.Title = "Размер массива N";
            this.chart1.ChartAreas["Area1"].AxisY.Title = "Время (Тики)";
            this.chart1.Legends.Add("Legend1");
            this.chart1.Legends["Legend1"].Title = "Алгоритмы";

            AddSeries("Выбором", System.Drawing.Color.Red);
            AddSeries("Вставками", System.Drawing.Color.Blue);
            AddSeries("Быстрая", System.Drawing.Color.Green);
            AddSeries("Пирамидальная", System.Drawing.Color.Orange);
            AddSeries("Поразрядная", System.Drawing.Color.Purple);

            // PANEL RIGHT
            this.panelRight.Location = new System.Drawing.Point(870, 10);
            this.panelRight.Size = new System.Drawing.Size(320, 600);
            this.panelRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            labelNmin.Text = "N min:";
            labelNmin.Location = new System.Drawing.Point(20, 20);
            labelNmin.AutoSize = true;

            labelNmax.Text = "N max:";
            labelNmax.Location = new System.Drawing.Point(20, 60);
            labelNmax.AutoSize = true;

            labelPoints.Text = "Количество точек:";
            labelPoints.Location = new System.Drawing.Point(20, 100);
            labelPoints.AutoSize = true;

            textNmin.Location = new System.Drawing.Point(180, 20);
            textNmin.Width = 100;

            textNmax.Location = new System.Drawing.Point(180, 60);
            textNmax.Width = 100;

            textPoints.Location = new System.Drawing.Point(180, 100);
            textPoints.Width = 100;

            radioRandom.Text = "Случайная";
            radioRandom.Location = new System.Drawing.Point(20, 160);
            radioRandom.AutoSize = true;
            radioRandom.Checked = true;

            radioAscending.Text = "Прямая";
            radioAscending.Location = new System.Drawing.Point(20, 190);
            radioAscending.AutoSize = true;

            radioDescending.Text = "Обратная";
            radioDescending.Location = new System.Drawing.Point(20, 220);
            radioDescending.AutoSize = true;

            btnRun.Text = "Запуск";
            btnRun.Location = new System.Drawing.Point(20, 270);
            btnRun.Size = new System.Drawing.Size(260, 40);
            btnRun.BackColor = System.Drawing.Color.LightGreen;

            panelRight.Controls.Add(labelNmin);
            panelRight.Controls.Add(labelNmax);
            panelRight.Controls.Add(labelPoints);
            panelRight.Controls.Add(textNmin);
            panelRight.Controls.Add(textNmax);
            panelRight.Controls.Add(textPoints);
            panelRight.Controls.Add(radioRandom);
            panelRight.Controls.Add(radioAscending);
            panelRight.Controls.Add(radioDescending);
            panelRight.Controls.Add(btnRun);

            // PANEL BOTTOM
            this.panelBottom.Location = new System.Drawing.Point(10, 620);
            this.panelBottom.Size = new System.Drawing.Size(1180, 60);
            this.panelBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            Button[] buttons = { btnSelection, btnInsertion, btnQuick, btnHeap, btnRadix };
            string[] names = { "Выбором", "Вставками", "Быстрая", "Пирамидальная", "Поразрядная" };

            int x = 20;
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Text = names[i];
                buttons[i].Location = new System.Drawing.Point(x, 15);
                buttons[i].Size = new System.Drawing.Size(150, 30);
                buttons[i].BackColor = System.Drawing.Color.LightGreen; // включено
                panelBottom.Controls.Add(buttons[i]);
                x += 170;
            }

            this.Controls.Add(chart1);
            this.Controls.Add(panelRight);
            this.Controls.Add(panelBottom);

            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void AddSeries(string name, System.Drawing.Color color)
        {
            var s = new System.Windows.Forms.DataVisualization.Charting.Series(name);
            s.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            s.BorderWidth = 3;
            s.Color = color;
            s.ChartArea = "Area1";
            this.chart1.Series.Add(s);
        }
    }
}
