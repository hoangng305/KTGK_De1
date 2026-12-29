using System.Text;
using KTGK_De1.Models;

namespace KTGK_De1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                LoadTaiKhoan();
                LoadGiaoDich(onlyDeposit: false);
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTaiKhoan()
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

        private void LoadGiaoDich(bool onlyDeposit)
        {
            using var db = new QLTKContext();
            IQueryable<GiaoDich> query = db.GiaoDiches;

            if (onlyDeposit)
            {
                query = query.Where(g => g.SoTien > 0);
            }

            var data = query
                .OrderBy(g => g.Id)
                .Select(g => new
                {
                    g.Id,
                    LoaiGD = g.SoTien > 0 ? "Nhận tiền" : "Rút tiền",
                    SoTien = Math.Abs(g.SoTien),
                    NoiDung = g.NoiDung ?? string.Empty,
                    g.STK
                })
                .ToList();

            dgvGiaoDich.DataSource = data;

            if (dgvGiaoDich.Columns["Id"] != null)
            {
                dgvGiaoDich.Columns["Id"]!.HeaderText = "ID";
                dgvGiaoDich.Columns["Id"]!.FillWeight = 45F;
            }
            if (dgvGiaoDich.Columns["LoaiGD"] != null)
            {
                dgvGiaoDich.Columns["LoaiGD"]!.HeaderText = "Loại GD";
                dgvGiaoDich.Columns["LoaiGD"]!.FillWeight = 85F;
            }
            if (dgvGiaoDich.Columns["SoTien"] != null)
            {
                dgvGiaoDich.Columns["SoTien"]!.HeaderText = "Số Tiền";
                dgvGiaoDich.Columns["SoTien"]!.FillWeight = 80F;
            }
            if (dgvGiaoDich.Columns["NoiDung"] != null)
            {
                dgvGiaoDich.Columns["NoiDung"]!.HeaderText = "Nội Dung";
                dgvGiaoDich.Columns["NoiDung"]!.FillWeight = 200F;
            }
            if (dgvGiaoDich.Columns["STK"] != null)
            {
                dgvGiaoDich.Columns["STK"]!.Visible = false;
            }
        }

        private void ResetForm()
        {
            if (cboSTK.Items.Count > 0)
            {
                cboSTK.SelectedIndex = 0;
            }

            cboLoaiGD.SelectedIndex = 0;
            txtSoTien.Clear();
            txtNoiDung.Clear();
            txtSoTien.Focus();
        }

        private static string? GetCellValue(DataGridViewRow row, string colName, string propName)
        {
            var grid = row.DataGridView;
            if (grid != null && grid.Columns.Contains(colName))
            {
                return row.Cells[colName].Value?.ToString();
            }
            if (grid != null && grid.Columns.Contains(propName))
            {
                return row.Cells[propName].Value?.ToString();
            }
            return null;
        }

        private void dgvGiaoDich_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            var row = dgvGiaoDich.Rows[e.RowIndex];
            string? stk = GetCellValue(row, "colSTK", "STK");
            string? loaiGD = GetCellValue(row, "colLoaiGD", "LoaiGD");
            string? soTien = GetCellValue(row, "colSoTien", "SoTien");
            string? noiDung = GetCellValue(row, "colNoiDung", "NoiDung");

            if (!string.IsNullOrEmpty(stk))
            {
                cboSTK.SelectedValue = stk;
            }

            if (!string.IsNullOrEmpty(loaiGD))
            {
                cboLoaiGD.SelectedItem = loaiGD;
            }

            txtSoTien.Text = soTien ?? string.Empty;
            txtNoiDung.Text = noiDung ?? string.Empty;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (cboSTK.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn số tài khoản!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string soTienText = txtSoTien.Text.Trim();
            if (!int.TryParse(soTienText, out int soTien) || soTien < 1 || soTien > 100000000)
            {
                MessageBox.Show("Vui lòng nhập số tiền từ 1-100000000!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoTien.Focus();
                return;
            }

            string stk = cboSTK.SelectedValue.ToString()!;
            bool isRutTien = cboLoaiGD.SelectedItem?.ToString() == "Rút tiền";

            try
            {
                using var db = new QLTKContext();
                var taiKhoan = db.TaiKhoans.FirstOrDefault(t => t.STK == stk);
                if (taiKhoan == null)
                {
                    MessageBox.Show("Không tìm thấy tài khoản!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (isRutTien)
                {
                    decimal tongGiaoDich = db.GiaoDiches
                        .Where(g => g.STK == stk)
                        .Select(g => (decimal)g.SoTien)
                        .Sum();
                    decimal soDuCuoiKy = taiKhoan.SoDuDauKy + tongGiaoDich;

                    if (soTien > soDuCuoiKy)
                    {
                        MessageBox.Show("Tài khoản không đủ số tiền để rút!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtSoTien.Focus();
                        return;
                    }
                }

                var gd = new GiaoDich
                {
                    STK = stk,
                    SoTien = isRutTien ? -soTien : soTien,
                    NoiDung = txtNoiDung.Text.Trim()
                };

                db.GiaoDiches.Add(gd);
                db.SaveChanges();

                MessageBox.Show("Thêm mới giao dịch thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadGiaoDich(onlyDeposit: false);
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm giao dịch: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuGuiTien_Click(object? sender, EventArgs e)
        {
            try
            {
                LoadGiaoDich(onlyDeposit: true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuSoDuCuoiKy_Click(object? sender, EventArgs e)
        {
            try
            {
                using var db = new QLTKContext();
                var listTK = db.TaiKhoans
                    .OrderBy(t => t.STK)
                    .Select(t => new
                    {
                        t.STK,
                        SDCK = t.SoDuDauKy + t.GiaoDiches.Select(g => (decimal)g.SoTien).Sum()
                    })
                    .ToList();

                var sb = new StringBuilder();
                sb.AppendLine("Số dư cuối kỳ:");
                for (int i = 0; i < listTK.Count; i++)
                {
                    sb.AppendLine($"{i + 1}. TK {listTK[i].STK} - SDCK: {listTK[i].SDCK:0}");
                }

                MessageBox.Show(sb.ToString().TrimEnd(), string.Empty,
                    MessageBoxButtons.OK, MessageBoxIcon.None);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tính số dư cuối kỳ: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuXuatBaoCao_Click(object? sender, EventArgs e)
        {
            using var frm = new frmSaoKe();
            frm.ShowDialog(this);
        }
    }
}
