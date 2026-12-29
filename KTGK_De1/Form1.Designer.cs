namespace KTGK_De1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            menuStrip1 = new MenuStrip();
            mnuChucNang = new ToolStripMenuItem();
            mnuGuiTien = new ToolStripMenuItem();
            mnuSoDuCuoiKy = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuXuatBaoCao = new ToolStripMenuItem();
            lblTitle = new Label();
            grpThongTin = new GroupBox();
            btnThem = new Button();
            txtNoiDung = new TextBox();
            lblNoiDung = new Label();
            txtSoTien = new TextBox();
            lblSoTien = new Label();
            cboLoaiGD = new ComboBox();
            lblGD = new Label();
            cboSTK = new ComboBox();
            lblSTK = new Label();
            dgvGiaoDich = new DataGridView();
            menuStrip1.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuChucNang });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(1006, 30);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuChucNang
            // 
            mnuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuGuiTien, mnuSoDuCuoiKy, toolStripSeparator1, mnuXuatBaoCao });
            mnuChucNang.Name = "mnuChucNang";
            mnuChucNang.Size = new Size(93, 24);
            mnuChucNang.Text = "Chức năng";
            // 
            // mnuGuiTien
            // 
            mnuGuiTien.Name = "mnuGuiTien";
            mnuGuiTien.ShortcutKeys = Keys.F1;
            mnuGuiTien.Size = new Size(265, 26);
            mnuGuiTien.Text = "Các giao dịch Gửi Tiền";
            mnuGuiTien.Click += mnuGuiTien_Click;
            // 
            // mnuSoDuCuoiKy
            // 
            mnuSoDuCuoiKy.Name = "mnuSoDuCuoiKy";
            mnuSoDuCuoiKy.ShortcutKeys = Keys.F2;
            mnuSoDuCuoiKy.Size = new Size(265, 26);
            mnuSoDuCuoiKy.Text = "Số Dư Cuối Kỳ";
            mnuSoDuCuoiKy.Click += mnuSoDuCuoiKy_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(262, 6);
            // 
            // mnuXuatBaoCao
            // 
            mnuXuatBaoCao.Name = "mnuXuatBaoCao";
            mnuXuatBaoCao.ShortcutKeys = Keys.Control | Keys.R;
            mnuXuatBaoCao.Size = new Size(265, 26);
            mnuXuatBaoCao.Text = "Xuất Báo cáo";
            mnuXuatBaoCao.Click += mnuXuatBaoCao_Click;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Blue;
            lblTitle.Location = new Point(14, 45);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(978, 59);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Thông tin giao dịch";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(txtNoiDung);
            grpThongTin.Controls.Add(lblNoiDung);
            grpThongTin.Controls.Add(txtSoTien);
            grpThongTin.Controls.Add(lblSoTien);
            grpThongTin.Controls.Add(cboLoaiGD);
            grpThongTin.Controls.Add(lblGD);
            grpThongTin.Controls.Add(cboSTK);
            grpThongTin.Controls.Add(lblSTK);
            grpThongTin.Location = new Point(21, 120);
            grpThongTin.Margin = new Padding(3, 4, 3, 4);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(3, 4, 3, 4);
            grpThongTin.Size = new Size(311, 420);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin giao dịch";
            // 
            // btnThem
            // 
            btnThem.Location = new Point(105, 355);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(105, 37);
            btnThem.TabIndex = 8;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Location = new Point(91, 195);
            txtNoiDung.Margin = new Padding(3, 4, 3, 4);
            txtNoiDung.Multiline = true;
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.ScrollBars = ScrollBars.Vertical;
            txtNoiDung.Size = new Size(201, 135);
            txtNoiDung.TabIndex = 7;
            // 
            // lblNoiDung
            // 
            lblNoiDung.AutoSize = true;
            lblNoiDung.Location = new Point(14, 199);
            lblNoiDung.Name = "lblNoiDung";
            lblNoiDung.Size = new Size(71, 20);
            lblNoiDung.TabIndex = 6;
            lblNoiDung.Text = "Nội dung";
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(91, 141);
            txtSoTien.Margin = new Padding(3, 4, 3, 4);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(166, 27);
            txtSoTien.TabIndex = 5;
            // 
            // lblSoTien
            // 
            lblSoTien.AutoSize = true;
            lblSoTien.Location = new Point(14, 145);
            lblSoTien.Name = "lblSoTien";
            lblSoTien.Size = new Size(61, 20);
            lblSoTien.TabIndex = 4;
            lblSoTien.Text = "Số Tiền:";
            // 
            // cboLoaiGD
            // 
            cboLoaiGD.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiGD.FormattingEnabled = true;
            cboLoaiGD.Items.AddRange(new object[] { "Nhận tiền", "Rút tiền" });
            cboLoaiGD.Location = new Point(91, 91);
            cboLoaiGD.Margin = new Padding(3, 4, 3, 4);
            cboLoaiGD.Name = "cboLoaiGD";
            cboLoaiGD.Size = new Size(166, 28);
            cboLoaiGD.TabIndex = 3;
            // 
            // lblGD
            // 
            lblGD.AutoSize = true;
            lblGD.Location = new Point(14, 95);
            lblGD.Name = "lblGD";
            lblGD.Size = new Size(30, 20);
            lblGD.TabIndex = 2;
            lblGD.Text = "GD";
            // 
            // cboSTK
            // 
            cboSTK.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSTK.FormattingEnabled = true;
            cboSTK.Location = new Point(91, 41);
            cboSTK.Margin = new Padding(3, 4, 3, 4);
            cboSTK.Name = "cboSTK";
            cboSTK.Size = new Size(166, 28);
            cboSTK.TabIndex = 1;
            // 
            // lblSTK
            // 
            lblSTK.AutoSize = true;
            lblSTK.Location = new Point(14, 45);
            lblSTK.Name = "lblSTK";
            lblSTK.Size = new Size(47, 20);
            lblSTK.TabIndex = 0;
            lblSTK.Text = "Số TK";
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.AllowUserToAddRows = false;
            dgvGiaoDich.AllowUserToDeleteRows = false;
            dgvGiaoDich.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGiaoDich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGiaoDich.BackgroundColor = SystemColors.AppWorkspace;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvGiaoDich.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoDich.Location = new Point(347, 120);
            dgvGiaoDich.Margin = new Padding(3, 4, 3, 4);
            dgvGiaoDich.MultiSelect = false;
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.RowHeadersWidth = 51;
            dgvGiaoDich.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiaoDich.Size = new Size(640, 420);
            dgvGiaoDich.TabIndex = 3;
            dgvGiaoDich.CellClick += dgvGiaoDich_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1006, 563);
            Controls.Add(dgvGiaoDich);
            Controls.Add(grpThongTin);
            Controls.Add(lblTitle);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý giao dịch";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuChucNang;
        private ToolStripMenuItem mnuGuiTien;
        private ToolStripMenuItem mnuSoDuCuoiKy;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuXuatBaoCao;
        private Label lblTitle;
        private GroupBox grpThongTin;
        private Label lblSTK;
        private ComboBox cboSTK;
        private Label lblGD;
        private ComboBox cboLoaiGD;
        private Label lblSoTien;
        private TextBox txtSoTien;
        private Label lblNoiDung;
        private TextBox txtNoiDung;
        private Button btnThem;
        private DataGridView dgvGiaoDich;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colLoaiGD;
        private DataGridViewTextBoxColumn colSoTien;
        private DataGridViewTextBoxColumn colNoiDung;
        private DataGridViewTextBoxColumn colSTK;
    }
}
