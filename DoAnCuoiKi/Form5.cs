using System;
using System.Windows.Forms;

namespace DoAnCuoiKi // Kiểm tra xem tên namespace có giống Form1 không
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
            // Đặt thuộc tính ẩn mật khẩu ngay khi form khởi tạo
            textBox2.UseSystemPasswordChar = true;
            textBox3.UseSystemPasswordChar = true;
        }

        // Sự kiện cho nút ĐĂNG KÝ
        private void button2_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu các TextBox bị null (tránh lỗi Runtime)
            if (textBox1 == null || textBox2 == null || textBox3 == null) return;

            string user = textBox1.Text.Trim();
            string pass = textBox2.Text.Trim();
            string confirm = textBox3.Text.Trim();

            // 1. Kiểm tra để trống
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Vui lòng điền đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra khớp mật khẩu
            if (pass != confirm)
            {
                MessageBox.Show("Mật khẩu xác nhận không trùng khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Thông báo thành công
            MessageBox.Show("Đã đổi mật khẩu!", "Chúc mừng", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        // Sự kiện cho Link quay lại
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}