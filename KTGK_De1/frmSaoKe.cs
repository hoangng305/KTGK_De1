using KTGK_De1.Models;
using Microsoft.Reporting.WinForms;

namespace KTGK_De1
{
    public partial class frmSaoKe : Form
    {
        public frmSaoKe()
        {
            InitializeComponent();
        }

        private void frmSaoKe_Load(object? sender, EventArgs e)
        {
            try
            {
                using var db = new QLTKContext();
                var listTK = db.TaiKhoans
                    .OrderBy(t => t.STK)
                    .ToList();

                cboSTK.DataSource = listTK;
                cboSTK.DisplayMember = nameof(TaiKhoan.STK);
                cboSTK.ValueMember = nameof(TaiKhoan.STK);

                if (cboSTK.Items.Count > 0)
                {
                    cboSTK.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách tài khoản: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXem_Click(object? sender, EventArgs e)
        {
            if (cboSTK.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn số tài khoản!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string stk = cboSTK.SelectedValue.ToString()!;
                using var db = new QLTKContext();

                var taiKhoan = db.TaiKhoans.FirstOrDefault(t => t.STK == stk);
                if (taiKhoan == null)
                {
                    MessageBox.Show("Không tìm thấy tài khoản!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var listGD = db.GiaoDiches
                    .Where(g => g.STK == stk)
                    .OrderBy(g => g.Id)
                    .Select(g => new
                    {
                        g.Id,
                        g.SoTien,
                        NoiDung = g.NoiDung ?? string.Empty
                    })
                    .ToList();

                string reportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "rptSaoKe.rdlc");
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.ReportPath = reportPath;

                var parameters = new[]
                {
                    new ReportParameter("pTenNH", taiKhoan.TenNH),
                    new ReportParameter("pSTK", taiKhoan.STK)
                };
                reportViewer1.LocalReport.SetParameters(parameters);
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsGiaoDich", listGD));
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xuất báo cáo: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
