using System;
using System.Drawing;
using System.Windows.Forms;

namespace DoAnCuoiKi
{
    public partial class FormMenu : Form
    {
        private Button btnBanBida;
        private Button btnDoAn;
        private Button btnBep;
        private Button btnThoat;
        private Button btnThanhToan;
        private Button btnDoanhThu; // ✅ FIX

        public FormMenu()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Hệ thống quản lý bida";
            this.Size = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(34, 40, 49);

            Label title = new Label();
            title.Text = "🎱 HỆ THỐNG QUẢN LÝ QUÁN BIDA";
            title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.AutoSize = true;
            title.Location = new Point(160, 60);

            // BÀN BIDA
            btnBanBida = new Button();
            btnBanBida.Text = "🎱 QUẢN LÝ BÀN BIDA";
            btnBanBida.Size = new Size(240, 80);
            btnBanBida.Location = new Point(90, 220);
            btnBanBida.BackColor = Color.FromArgb(0, 173, 181);
            btnBanBida.ForeColor = Color.White;
            btnBanBida.FlatStyle = FlatStyle.Flat;
            btnBanBida.Click += btnBanBida_Click;

            // ĐỒ ĂN
            btnDoAn = new Button();
            btnDoAn.Text = "🍔 ĐẶT ĐỒ ĂN";
            btnDoAn.Size = new Size(240, 80);
            btnDoAn.Location = new Point(360, 220);
            btnDoAn.BackColor = Color.DarkOrange;
            btnDoAn.ForeColor = Color.White;
            btnDoAn.FlatStyle = FlatStyle.Flat;
            btnDoAn.Click += btnDoAn_Click;

            // BẾP
            btnBep = new Button();
            btnBep.Text = "👨‍🍳 QUẢN LÝ BẾP";
            btnBep.Size = new Size(240, 80);
            btnBep.Location = new Point(630, 220);
            btnBep.BackColor = Color.SeaGreen;
            btnBep.ForeColor = Color.White;
            btnBep.FlatStyle = FlatStyle.Flat;
            btnBep.Click += btnBep_Click;

            // DOANH THU ✅
            btnDoanhThu = new Button();
            btnDoanhThu.Text = "📊 TỔNG DOANH THU";
            btnDoanhThu.Size = new Size(240, 80);
            btnDoanhThu.Location = new Point(90, 320);
            btnDoanhThu.BackColor = Color.SteelBlue;
            btnDoanhThu.ForeColor = Color.White;
            btnDoanhThu.FlatStyle = FlatStyle.Flat;
            btnDoanhThu.Click += btnDoanhThu_Click; // ✅ đúng tên

            // THANH TOÁN
            btnThanhToan = new Button();
            btnThanhToan.Text = "💳 THANH TOÁN";
            btnThanhToan.Size = new Size(240, 80);
            btnThanhToan.Location = new Point(360, 320);
            btnThanhToan.BackColor = Color.MediumPurple;
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Click += btnThanhToan_Click;

            // THOÁT
            btnThoat = new Button();
            btnThoat.Text = "❌ THOÁT";
            btnThoat.Size = new Size(200, 60);
            btnThoat.Location = new Point(360, 450);
            btnThoat.BackColor = Color.Firebrick;
            btnThoat.ForeColor = Color.White;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Click += btnThoat_Click;

            this.Controls.Add(title);
            this.Controls.Add(btnBanBida);
            this.Controls.Add(btnDoAn);
            this.Controls.Add(btnBep);
            this.Controls.Add(btnDoanhThu); 
            this.Controls.Add(btnThanhToan);
            this.Controls.Add(btnThoat);
        }

        private void btnBanBida_Click(object sender, EventArgs e)
        {
            new FormBanBida().Show();
        }

        private void btnDoAn_Click(object sender, EventArgs e)
        {
            new FormDatDoAn().Show();
        }

        private void btnBep_Click(object sender, EventArgs e)
        {
            new FormQuanLyMon().Show();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            new FormThanhToan().ShowDialog();
        }

        // ✅ FIX CHUẨN
        private void btnDoanhThu_Click(object sender, EventArgs e)
        {
            new FormDoanhThu().ShowDialog();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FormMenu
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "FormMenu";
            this.Load += new System.EventHandler(this.FormMenu_Load);
            this.ResumeLayout(false);

        }

        private void FormMenu_Load(object sender, EventArgs e)
        {

        }
    }
}