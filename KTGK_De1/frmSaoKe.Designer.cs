using Microsoft.Reporting.WinForms;

namespace KTGK_De1
{
    partial class frmSaoKe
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
            pnlTop = new Panel();
            btnXem = new Button();
            cboSTK = new ComboBox();
            lblSTK = new Label();
            reportViewer1 = new ReportViewer();
            pnlTop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(btnXem);
            pnlTop.Controls.Add(cboSTK);
            pnlTop.Controls.Add(lblSTK);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(760, 48);
            pnlTop.TabIndex = 0;
            // 
            // lblSTK
            // 
            lblSTK.AutoSize = true;
            lblSTK.Location = new Point(220, 16);
            lblSTK.Name = "lblSTK";
            lblSTK.Size = new Size(37, 15);
            lblSTK.TabIndex = 0;
            lblSTK.Text = "Số TK";
            // 
            // cboSTK
            // 
            cboSTK.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSTK.FormattingEnabled = true;
            cboSTK.Location = new Point(268, 12);
            cboSTK.Name = "cboSTK";
            cboSTK.Size = new Size(165, 23);
            cboSTK.TabIndex = 1;
            // 
            // btnXem
            // 
            btnXem.Location = new Point(448, 11);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(92, 25);
            btnXem.TabIndex = 2;
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = true;
            btnXem.Click += btnXem_Click;
            // 
            // reportViewer1
            // 
            reportViewer1.Dock = DockStyle.Fill;
            reportViewer1.Location = new Point(0, 48);
            reportViewer1.Name = "reportViewer1";
            reportViewer1.Size = new Size(760, 432);
            reportViewer1.TabIndex = 1;
            // 
            // frmSaoKe
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 480);
            Controls.Add(reportViewer1);
            Controls.Add(pnlTop);
            Name = "frmSaoKe";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thống kê";
            Load += frmSaoKe_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblSTK;
        private ComboBox cboSTK;
        private Button btnXem;
        private ReportViewer reportViewer1;
    }
}
