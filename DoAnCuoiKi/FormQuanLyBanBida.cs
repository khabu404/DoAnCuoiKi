using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BidaUltimate
{
    public partial class FormQuanLyBanBida : Form
    {
        Dictionary<int, DateTime> startTimes = new Dictionary<int, DateTime>();
        int currentTable = -1;
        int totalFood = 0;

        public FormQuanLyBanBida()
        {
            InitializeComponent();
            InitTables();
        }

        void InitTables()
        {
            flow.Controls.Clear();

            for (int i = 1; i <= 10; i++)
            {
                Button b = new Button();
                b.Width = 80;
                b.Height = 60;
                b.Text = "Bàn " + i;
                b.Tag = i;
                b.BackColor = Color.LightGreen;

                b.Click += Table_Click;

                flow.Controls.Add(b);
            }
        }

        private void Table_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;
            int table = (int)b.Tag;

            currentTable = table;
            lblTable.Text = "Bàn: " + table;

            if (!startTimes.ContainsKey(table))
            {
                startTimes[table] = DateTime.Now;
            }
        }

        private void btnAddFood_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFood.Text) || string.IsNullOrEmpty(txtPrice.Text))
            {
                MessageBox.Show("Nhập đầy đủ món!");
                return;
            }

            int price;
            if (!int.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Giá không hợp lệ!");
                return;
            }

            int qty = (int)numQty.Value;
            int total = price * qty;

            dataGridView1.Rows.Add(txtFood.Text, price, qty, total);

            totalFood += total;
            lblFoodTotal.Text = totalFood.ToString("N0") + " đ";
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (currentTable == -1)
            {
                MessageBox.Show("Chọn bàn!");
                return;
            }

            double money = 0;

            if (startTimes.ContainsKey(currentTable))
            {
                double h = (DateTime.Now - startTimes[currentTable]).TotalHours;
                money = h * 60000;
            }

            money += totalFood;

            MessageBox.Show("Tổng tiền: " + money.ToString("N0") + " đ");

            startTimes.Remove(currentTable);
            totalFood = 0;
            lblFoodTotal.Text = "0 đ";
            dataGridView1.Rows.Clear();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void flow_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}