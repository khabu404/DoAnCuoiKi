using System;
using System.Drawing;
using System.Windows.Forms;

namespace DoAnCuoiKi
{
    public partial class FormBanBida : Form
    {
        public FormBanBida()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            // =========================
            // FORM
            // =========================
            this.Text = "Quản lý bàn bida";

            this.Size = new Size(800, 520);

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.BackColor =
                Color.FromArgb(34, 40, 49);

            this.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            // =========================
            // TITLE
            // =========================
            Label title = new Label();

            title.Text =
                "🎱 QUẢN LÝ BÀN BIDA";

            title.Font =
                new Font(
                    "Segoe UI",
                    22,
                    FontStyle.Bold);

            title.ForeColor =
                Color.White;

            title.AutoSize = true;

            title.Location =
                new Point(210, 30);

            // =========================
            // PANEL BÀN
            // =========================
            FlowLayoutPanel panel =
                new FlowLayoutPanel();

            panel.Location =
                new Point(55, 120);

            panel.Size =
                new Size(680, 260);

            panel.BackColor =
                Color.Transparent;

            // =========================
            // TẠO 6 BÀN
            // =========================
            for (int i = 1; i <= 6; i++)
            {
                Button table =
                    new Button();

                table.Text =
                    "🎱 Bàn " + i +
                    "\n🟢 Trống";

                table.Size =
                    new Size(180, 90);

                table.Margin =
                    new Padding(15);

                table.Font =
                    new Font(
                        "Segoe UI",
                        11,
                        FontStyle.Bold);

                table.BackColor =
                    Color.FromArgb(0, 173, 181);

                table.ForeColor =
                    Color.White;

                table.FlatStyle =
                    FlatStyle.Flat;

                table.FlatAppearance.BorderSize = 0;

                table.Cursor =
                    Cursors.Hand;

                // =========================
                // CLICK BÀN
                // =========================
                table.Click += (s, e) =>
                {
                    MessageBox.Show(
                        table.Text,
                        "Thông tin bàn",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                };

                // =========================
                // HOVER EFFECT
                // =========================
                table.MouseEnter += (s, e) =>
                {
                    table.BackColor =
                        Color.FromArgb(0, 200, 210);
                };

                table.MouseLeave += (s, e) =>
                {
                    table.BackColor =
                        Color.FromArgb(0, 173, 181);
                };

                panel.Controls.Add(table);
            }

            // =========================
            // BUTTON ĐÓNG
            // =========================
            Button btnClose =
                new Button();

            btnClose.Text =
                "❌ Đóng";

            btnClose.Size =
                new Size(160, 50);

            btnClose.Location =
                new Point(310, 420);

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
                    10,
                    FontStyle.Bold);

            btnClose.Cursor =
                Cursors.Hand;

            btnClose.Click += (s, e) =>
            {
                this.Close();
            };

            // =========================
            // ADD CONTROL
            // =========================
            this.Controls.Add(title);

            this.Controls.Add(panel);

            this.Controls.Add(btnClose);
        }

        private void FormBanBida_Load(object sender, EventArgs e)
        {

        }
    }
}