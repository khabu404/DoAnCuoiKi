using System;
using System.Drawing;
using System.Windows.Forms;

namespace DoAnCuoiKi
{
    public partial class FormQuanLyMon : Form   // ⚠️ QUAN TRỌNG
    {
        public FormQuanLyMon()
        {
            InitializeComponent();
        }

        private void FormQuanLyMon_Load(object sender, EventArgs e)
        {
            dgvBep.Rows.Add("Cơm chiên", 2, "Bàn 1", "Chưa nấu");
            dgvBep.Rows.Add("Phở bò", 1, "Bàn 2", "Chưa nấu");
        }

        private void dgvBep_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnDaNau_Click(object sender, EventArgs e)
        {
            if (dgvBep.CurrentRow != null)
            {
                var row = dgvBep.CurrentRow;
                row.Cells["colTrangThai"].Value = "Đã nấu";
                row.DefaultCellStyle.BackColor = Color.LightGreen;
            }
        }
    }
}