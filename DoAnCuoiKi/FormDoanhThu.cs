using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace DoAnCuoiKi
{
    public class FormDoanhThu : Form
    {
        private Label lbl;
        private Chart chart;

        public static double TongTien = 0;

        public FormDoanhThu()
        {
            this.Text = "📊 Doanh Thu";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterScreen;

            lbl = new Label()
            {
                Location = new Point(200, 20),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true
            };

            chart = new Chart()
            {
                Size = new Size(500, 250),
                Location = new Point(40, 80)
            };

            chart.ChartAreas.Add(new ChartArea());

            Series s = new Series();
            s.ChartType = SeriesChartType.Column;
            chart.Series.Add(s);

            this.Controls.Add(lbl);
            this.Controls.Add(chart);

            // 🔥 AUTO UPDATE KHI MỞ
            this.Load += (s1, e1) => CapNhat();
        }

        public static void CongTien(double t)
        {
            TongTien += t;
        }

        private void CapNhat()
        {
            lbl.Text = "Tổng: " + TongTien.ToString("N0") + " VNĐ";

            chart.Series[0].Points.Clear();
            chart.Series[0].Points.AddXY("Doanh thu", TongTien);
        }
    }
}