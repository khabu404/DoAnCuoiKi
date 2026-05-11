using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace DoAnCuoiKi
{
    public partial class FormDatDoAn : Form
    {
        public static List<string[]> dsMonDaDat =
            new List<string[]>();

        ComboBox cbFood;
        ComboBox cbTable;

        NumericUpDown num;

        Button btnOrder;
        Button btnClose;

        public FormDatDoAn()
        {
            InitializeComponent();

            SetupUI();
        }

        private void SetupUI()
        {
            this.BackColor =
                Color.FromArgb(34, 40, 49);

            // TITLE
            Label title = new Label();

            title.Text =
                "🍔 ĐẶT ĐỒ ĂN";

            title.Font =
                new Font(
                    "Segoe UI",
                    22,
                    FontStyle.Bold);

            title.ForeColor =
                Color.DarkOrange;

            title.AutoSize = true;

            title.Location =
                new Point(250, 30);

            // LABEL FOOD
            Label lblFood =
                new Label();

            lblFood.Text =
                "Món ăn";

            lblFood.ForeColor =
                Color.White;

            lblFood.Font =
                new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold);

            lblFood.Location =
                new Point(120, 120);

            // COMBO FOOD
            cbFood =
                new ComboBox();

            cbFood.Location =
                new Point(250, 115);

            cbFood.Size =
                new Size(300, 35);

            cbFood.Font =
                new Font(
                    "Segoe UI",
                    11);

            cbFood.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cbFood.Items.AddRange(
                new string[]
                {
                    "Mì xào",
                    "Cơm chiên",
                    "Gà rán",
                    "Nước ngọt",
                    "Cafe",
                    "Trà sữa"
                });

            // LABEL QUANTITY
            Label lblQuantity =
                new Label();

            lblQuantity.Text =
                "Số lượng";

            lblQuantity.ForeColor =
                Color.White;

            lblQuantity.Font =
                new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold);

            lblQuantity.Location =
                new Point(120, 190);

            // NUMERIC
            num =
                new NumericUpDown();

            num.Location =
                new Point(250, 185);

            num.Size =
                new Size(120, 35);

            num.Minimum = 1;

            num.Maximum = 20;

            num.Font =
                new Font(
                    "Segoe UI",
                    11);

            // LABEL TABLE
            Label lblTable =
                new Label();

            lblTable.Text =
                "Chọn bàn";

            lblTable.ForeColor =
                Color.White;

            lblTable.Font =
                new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold);

            lblTable.Location =
                new Point(120, 260);

            // COMBO TABLE
            cbTable =
                new ComboBox();

            cbTable.Location =
                new Point(250, 255);

            cbTable.Size =
                new Size(300, 35);

            cbTable.Font =
                new Font(
                    "Segoe UI",
                    11);

            cbTable.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cbTable.Items.AddRange(
                new string[]
                {
                    "Bàn 1",
                    "Bàn 2",
                    "Bàn 3",
                    "Bàn 4",
                    "Bàn 5",
                    "Bàn 6",
                    "Bàn 7",
                    "Bàn 8",
                    "Bàn 9",
                    "Bàn 10"
                });

            // BUTTON ORDER
            btnOrder =
                new Button();

            btnOrder.Text =
                "🍔 Đặt món";

            btnOrder.Size =
                new Size(170, 50);

            btnOrder.Location =
                new Point(180, 360);

            btnOrder.BackColor =
                Color.DarkOrange;

            btnOrder.ForeColor =
                Color.White;

            btnOrder.FlatStyle =
                FlatStyle.Flat;

            btnOrder.FlatAppearance.BorderSize = 0;

            btnOrder.Font =
                new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold);

            btnOrder.Click +=
                BtnOrder_Click;

            // BUTTON CLOSE
            btnClose =
                new Button();

            btnClose.Text =
                "❌ Đóng";

            btnClose.Size =
                new Size(170, 50);

            btnClose.Location =
                new Point(400, 360);

            btnClose.BackColor =
                Color.Firebrick;

            btnClose.ForeColor =
                Color.White;

            btnClose.FlatStyle =
                FlatStyle.Flat;

            btnClose.FlatAppearance.BorderSize = 0;

            btnClose.Font =
                new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold);

            btnClose.Click +=
                (s, e) =>
                {
                    this.Close();
                };

            // ADD
            this.Controls.Add(title);

            this.Controls.Add(lblFood);
            this.Controls.Add(cbFood);

            this.Controls.Add(lblQuantity);
            this.Controls.Add(num);

            this.Controls.Add(lblTable);
            this.Controls.Add(cbTable);

            this.Controls.Add(btnOrder);
            this.Controls.Add(btnClose);
        }

        private void BtnOrder_Click(
            object sender,
            EventArgs e)
        {
            if (cbFood.Text == "" ||
                cbTable.Text == "")
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ!");

                return;
            }

            dsMonDaDat.Add(
                new string[]
                {
                    cbFood.Text,
                    num.Value.ToString(),
                    cbTable.Text,
                    "Đang chờ"
                });

            MessageBox.Show(
                "Đặt món thành công!");
        }

        private void FormDatDoAn_Load(object sender, EventArgs e)
        {

        }
    }
}