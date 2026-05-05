using System;
using System.Diagnostics;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Algorithms3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            btnSelection.Click += ToggleSeries;
            btnInsertion.Click += ToggleSeries;
            btnQuick.Click += ToggleSeries;
            btnHeap.Click += ToggleSeries;
            btnRadix.Click += ToggleSeries;

            btnRun.Click += RunAll;
        }
 
        private void ToggleSeries(object sender, EventArgs e)
        {
            Button b = sender as Button;
            var series = chart1.Series[b.Text];

            series.Enabled = !series.Enabled;

            b.BackColor = series.Enabled
                ? System.Drawing.Color.LightGreen
                : System.Drawing.Color.LightCoral;
        }
 
        private void RunAll(object sender, EventArgs e)
        {
            int nMin, nMax, points;

            if (!int.TryParse(textNmin.Text, out nMin) || nMin <= 0)
            {
                MessageBox.Show("Неверный формат N min");
                return;
            }

            if (!int.TryParse(textNmax.Text, out nMax) || nMax <= 0 || nMax < nMin)
            {
                MessageBox.Show("Неверный формат N max");
                return;
            }

            if (!int.TryParse(textPoints.Text, out points) || points < 2)
            {
                MessageBox.Show("Количество точек должно быть >= 2");
                return;
            }

            foreach (var s in chart1.Series)
                s.Points.Clear();

            for (int i = 0; i < points; i++)
            {
                int n = nMin + (nMax - nMin) * i / (points - 1);
                int[] data = Generate(n);

                Measure("Выбором", data, Sorting.SelectionSort);
                Measure("Вставками", data, Sorting.InsertionSort);
                Measure("Быстрая", data, Sorting.QuickSort);
                Measure("Пирамидальная", data, Sorting.HeapSort);
                Measure("Поразрядная", data, Sorting.RadixSort);
            }
        }

 
        private void Measure(string name, int[] original, Action<int[]> sort)
        {
            int[] arr = new int[original.Length];
            Array.Copy(original, arr, arr.Length);

            Stopwatch sw = Stopwatch.StartNew();
            sort(arr);
            sw.Stop();

            chart1.Series[name].Points.AddXY(arr.Length, sw.ElapsedTicks);
        }
 
        private int[] Generate(int n)
        {
            if (radioRandom.Checked)
                return DataGenerator.GenerateRandom(n);

            if (radioAscending.Checked)
                return DataGenerator.GenerateAscending(n);

            return DataGenerator.GenerateDescending(n);
        }
    }
}
