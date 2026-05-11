using System;
using System.Drawing;
using System.Windows.Forms;

namespace DoAnCuoiKi
{
    public class FormThanhToan : Form
    {
        private ListView lvHoaDon;
        private Label lblTongTien;
        private Button btnThanhToan;
        private Button btnDong;

        public FormThanhToan()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Thanh Toán";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            lvHoaDon = new ListView();
            lvHoaDon.Location = new Point(20, 20);
            lvHoaDon.Size = new Size(540, 280);
            lvHoaDon.View = View.Details;
            lvHoaDon.FullRowSelect = true;

            lvHoaDon.Columns.Add("Tên món", 150);
            lvHoaDon.Columns.Add("Số lượng", 80);
            lvHoaDon.Columns.Add("Giá", 120);
            lvHoaDon.Columns.Add("Thành tiền", 150);

            lblTongTien = new Label();
            lblTongTien.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTongTien.Location = new Point(20, 320);
            lblTongTien.AutoSize = true;

            btnThanhToan = new Button();
            btnThanhToan.Text = "Thanh Toán";
            btnThanhToan.Size = new Size(150, 40);
            btnThanhToan.Location = new Point(200, 380);
            btnThanhToan.BackColor = Color.MediumPurple;
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Click += BtnThanhToan_Click;

            btnDong = new Button();
            btnDong.Text = "Đóng";
            btnDong.Size = new Size(100, 40);
            btnDong.Location = new Point(380, 380);
            btnDong.Click += (s, e) => this.Close();

            this.Controls.Add(lvHoaDon);
            this.Controls.Add(lblTongTien);
            this.Controls.Add(btnThanhToan);
            this.Controls.Add(btnDong);

            // DEMO
            AddItem("Cafe", 2, 20000);
            AddItem("Trà sữa", 1, 30000);

            CapNhatTongTien();
        }

        void AddItem(string ten, int sl, double gia)
        {
            double thanhTien = sl * gia;

            ListViewItem item = new ListViewItem(ten);
            item.SubItems.Add(sl.ToString());
            item.SubItems.Add(gia.ToString("N0"));
            item.SubItems.Add(thanhTien.ToString("N0"));

            lvHoaDon.Items.Add(item);
        }

        void CapNhatTongTien()
        {
            double tong = 0;

            foreach (ListViewItem item in lvHoaDon.Items)
            {
                tong += Convert.ToDouble(item.SubItems[3].Text.Replace(",", ""));
            }

            lblTongTien.Text = "Tổng tiền: " + tong.ToString("N0") + " VNĐ";
        }

        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            double tongTien = 0;

            foreach (ListViewItem item in lvHoaDon.Items)
            {
                tongTien += Convert.ToDouble(item.SubItems[3].Text.Replace(",", ""));
            }

            // 🔥 CỘNG DOANH THU
            FormDoanhThu.CongTien(tongTien);

            MessageBox.Show("Thanh toán thành công!");

            lvHoaDon.Items.Clear();
            lblTongTien.Text = "Tổng tiền: 0 VNĐ";

            // 🔥 MỞ NGAY FORM DOANH THU (REALTIME)
            new FormDoanhThu().Show();

            this.Close();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FormThanhToan
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "FormThanhToan";
            this.Load += new System.EventHandler(this.FormThanhToan_Load);
            this.ResumeLayout(false);

        }

        private void FormThanhToan_Load(object sender, EventArgs e)
        {

        }
    }
}