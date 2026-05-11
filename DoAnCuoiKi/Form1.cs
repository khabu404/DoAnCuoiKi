using System;
using System.Windows.Forms;

namespace DoAnCuoiKi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            textBox2.PasswordChar = '*';
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có muốn thoát không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ thông tin!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // LOGIN
            if (username == "admin" &&
                password == "123456")
            {
                MessageBox.Show(
                    "Đăng nhập thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Hide();

                FormMenu menu = new FormMenu();

                menu.FormClosed += (s, args) =>
                {
                    this.Close();
                };

                menu.Show();
            }
            else
            {
                MessageBox.Show(
                    "Sai tài khoản hoặc mật khẩu!",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                textBox2.Clear();
                textBox1.Focus();
            }
        }

        private void checkBox1_CheckedChanged(
            object sender,
            EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox2.PasswordChar = '\0';
            }
            else
            {
                textBox2.PasswordChar = '*';
            }
        }

        // QUÊN MẬT KHẨU
        private void linkLabel3_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            Form4 f4 = new Form4();
            f4.ShowDialog();
        }

        // ĐỔI MẬT KHẨU
        private void linkLabel4_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            Form5 f5 = new Form5();
            f5.ShowDialog();
        }

        private void Form1_Load(
            object sender,
            EventArgs e)
        {
            linkLabel3.Text = "Quên mật khẩu?";
            linkLabel4.Text = "Đổi mật khẩu";
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}