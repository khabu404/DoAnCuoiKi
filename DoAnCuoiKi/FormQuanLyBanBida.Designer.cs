namespace BidaUltimate
{
    partial class FormQuanLyBanBida
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.FlowLayoutPanel flow;
        private System.Windows.Forms.Label lblTable;
        private System.Windows.Forms.TextBox txtFood;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.Button btnAddFood;
        private System.Windows.Forms.Label lblFoodTotal;
        private System.Windows.Forms.Button btnPay;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTable = new System.Windows.Forms.Label();
            this.txtFood = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.btnAddFood = new System.Windows.Forms.Button();
            this.lblFoodTotal = new System.Windows.Forms.Label();
            this.btnPay = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.TenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Gia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // flow
            // 
            this.flow.AutoScroll = true;
            this.flow.Location = new System.Drawing.Point(12, 12);
            this.flow.Name = "flow";
            this.flow.Size = new System.Drawing.Size(300, 250);
            this.flow.TabIndex = 0;
            this.flow.Paint += new System.Windows.Forms.PaintEventHandler(this.flow_Paint);
            // 
            // lblTable
            // 
            this.lblTable.Location = new System.Drawing.Point(12, 270);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(200, 29);
            this.lblTable.TabIndex = 1;
            this.lblTable.Text = "Bàn:";
            // 
            // txtFood
            // 
            this.txtFood.Location = new System.Drawing.Point(340, 20);
            this.txtFood.Name = "txtFood";
            this.txtFood.Size = new System.Drawing.Size(210, 22);
            this.txtFood.TabIndex = 2;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(575, 21);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(80, 22);
            this.txtPrice.TabIndex = 3;
            // 
            // numQty
            // 
            this.numQty.Location = new System.Drawing.Point(678, 20);
            this.numQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQty.Name = "numQty";
            this.numQty.Size = new System.Drawing.Size(91, 22);
            this.numQty.TabIndex = 4;
            this.numQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnAddFood
            // 
            this.btnAddFood.Location = new System.Drawing.Point(797, 21);
            this.btnAddFood.Name = "btnAddFood";
            this.btnAddFood.Size = new System.Drawing.Size(75, 23);
            this.btnAddFood.TabIndex = 5;
            this.btnAddFood.Text = "Thêm";
            this.btnAddFood.Click += new System.EventHandler(this.btnAddFood_Click);
            // 
            // lblFoodTotal
            // 
            this.lblFoodTotal.Location = new System.Drawing.Point(330, 270);
            this.lblFoodTotal.Name = "lblFoodTotal";
            this.lblFoodTotal.Size = new System.Drawing.Size(100, 29);
            this.lblFoodTotal.TabIndex = 7;
            this.lblFoodTotal.Text = "0 đ";
            // 
            // btnPay
            // 
            this.btnPay.Location = new System.Drawing.Point(787, 270);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(97, 29);
            this.btnPay.TabIndex = 8;
            this.btnPay.Text = "Thanh toán";
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeight = 29;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TenMon,
            this.Gia,
            this.SoLuong,
            this.ThanhTien});
            this.dataGridView1.Location = new System.Drawing.Point(330, 60);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(554, 200);
            this.dataGridView1.TabIndex = 6;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // TenMon
            // 
            this.TenMon.HeaderText = "Tên món";
            this.TenMon.MinimumWidth = 6;
            this.TenMon.Name = "TenMon";
            this.TenMon.Width = 125;
            // 
            // Gia
            // 
            this.Gia.HeaderText = "Giá";
            this.Gia.MinimumWidth = 6;
            this.Gia.Name = "Gia";
            this.Gia.Width = 125;
            // 
            // SoLuong
            // 
            this.SoLuong.HeaderText = "Số lượng";
            this.SoLuong.MinimumWidth = 6;
            this.SoLuong.Name = "SoLuong";
            this.SoLuong.Width = 125;
            // 
            // ThanhTien
            // 
            this.ThanhTien.HeaderText = "Thành tiền";
            this.ThanhTien.MinimumWidth = 6;
            this.ThanhTien.Name = "ThanhTien";
            this.ThanhTien.Width = 125;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(918, 334);
            this.Controls.Add(this.flow);
            this.Controls.Add(this.lblTable);
            this.Controls.Add(this.txtFood);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.numQty);
            this.Controls.Add(this.btnAddFood);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblFoodTotal);
            this.Controls.Add(this.btnPay);
            this.Name = "MainForm";
            this.Text = "Quản lý Bida";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn Gia;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThanhTien;
    }
}