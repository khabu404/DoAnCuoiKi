using System;
using System.Windows.Forms;

namespace DoAnCuoiKi
{
    partial class FormQuanLyMon : Form   // ⚠️ FIX Ở ĐÂY
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvBep;
        private Button btnDaNau;

        private DataGridViewTextBoxColumn colTenMon;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colBan;
        private DataGridViewTextBoxColumn colTrangThai;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvBep = new DataGridView();
            this.btnDaNau = new Button();

            this.colTenMon = new DataGridViewTextBoxColumn();
            this.colSoLuong = new DataGridViewTextBoxColumn();
            this.colBan = new DataGridViewTextBoxColumn();
            this.colTrangThai = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)(this.dgvBep)).BeginInit();
            this.SuspendLayout();

            // dgvBep
            this.dgvBep.AllowUserToAddRows = false;
            this.dgvBep.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBep.Columns.AddRange(new DataGridViewColumn[] {
                this.colTenMon,
                this.colSoLuong,
                this.colBan,
                this.colTrangThai
            });
            this.dgvBep.Location = new System.Drawing.Point(30, 20);
            this.dgvBep.Size = new System.Drawing.Size(720, 250);
            this.dgvBep.CellContentClick += new DataGridViewCellEventHandler(this.dgvBep_CellContentClick);

            // Columns
            this.colTenMon.HeaderText = "Tên món";
            this.colTenMon.Name = "colTenMon";

            this.colSoLuong.HeaderText = "Số lượng";
            this.colSoLuong.Name = "colSoLuong";

            this.colBan.HeaderText = "Bàn";
            this.colBan.Name = "colBan";

            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.Name = "colTrangThai";

            // btnDaNau
            this.btnDaNau.Text = "✔ Đã nấu xong";
            this.btnDaNau.BackColor = System.Drawing.Color.SeaGreen;
            this.btnDaNau.ForeColor = System.Drawing.Color.White;
            this.btnDaNau.FlatStyle = FlatStyle.Flat;
            this.btnDaNau.Location = new System.Drawing.Point(280, 300);
            this.btnDaNau.Size = new System.Drawing.Size(220, 45);
            this.btnDaNau.Click += new EventHandler(this.btnDaNau_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(800, 380);
            this.Controls.Add(this.dgvBep);
            this.Controls.Add(this.btnDaNau);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản lý món ăn";
            this.Load += new EventHandler(this.FormQuanLyMon_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvBep)).EndInit();
            this.ResumeLayout(false);
        }
    }
}