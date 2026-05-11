using System;
using System.Windows.Forms;

namespace DoAnCuoiKi
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            // Ẩn mật khẩu khi nhập
            textBox2.PasswordChar = '*';
            textBox3.PasswordChar = '*';
        }

        // Nút XÁC NHẬN đổi mật khẩu
        private void button2_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text;
            string newPass = textBox2.Text;
            string confirmPass = textBox3.Text;

            // 1. Kiểm tra trống
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(newPass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                return;
            }

            // 2. Kiểm tra mật khẩu khớp nhau
            if (newPass != confirmPass)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi");
                return;
            }

            // 3. Logic xử lý đổi mật khẩu (Ví dụ: Cập nhật vào DB)
            MessageBox.Show($"Đặt lại mật khẩu thành công cho tài khoản: {email}", "Thành công");

            // Đóng form này để quay lại form đăng nhập
            this.Close();
        }

        // LinkLabel để quay lại trang Đăng nhập
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close(); // Đóng form hiện tại
        }

        // Các sự kiện TextChanged có thể để trống nếu không xử lý logic realtime
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}