using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BUS;
using DAL.Entities;

namespace GUI
{
    public partial class Form1 : Form
    {
        private readonly CandidateBUS candidateBUS = new CandidateBUS();
        private readonly SkillBUS skillBUS = new SkillBUS();
        private readonly JobBUS jobBUS = new JobBUS();
        private int? dangChonCVNo = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                jobBUS.SeedSampleDataIfEmpty();
                LoadDanhSachKyNang();
                LoadDanhSachUngVien();
            }
            catch (Exception ex)
            {
                string loi = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Lỗi tải dữ liệu: " + loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachKyNang()
        {
            clbKyNang.Items.Clear();
            var dsKyNang = skillBUS.GetAll();
            foreach (var item in dsKyNang)
            {
                clbKyNang.Items.Add(item);
            }
            clbKyNang.DisplayMember = "SkillName";
            clbKyNang.ValueMember = "SkillNo";
        }

        private void LoadDanhSachUngVien()
        {
            dgvUngVien.Rows.Clear();
            var dsUngVien = candidateBUS.GetAll();
            foreach (var uv in dsUngVien)
            {
                dgvUngVien.Rows.Add(
                    uv.CVNo,
                    uv.FullName,
                    uv.EmailAddress,
                    uv.WorkExperienceYear,
                    uv.ExpectedSalary
                );
            }
        }

        private void BoTickTatCaKyNang()
        {
            for (int i = 0; i < clbKyNang.Items.Count; i++)
            {
                clbKyNang.SetItemChecked(i, false);
            }
        }

        private void XoaTrangThongTin()
        {
            txtHoTen.Clear();
            txtEmail.Clear();
            txtKinhNghiem.Clear();
            txtLuong.Clear();
            dangChonCVNo = null;
            BoTickTatCaKyNang();
        }

        private void dgvUngVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                DataGridViewRow row = dgvUngVien.Rows[e.RowIndex];
                if (row.Cells[0].Value == null)
                {
                    return;
                }

                int cvNo = Convert.ToInt32(row.Cells[0].Value);
                dangChonCVNo = cvNo;

                txtHoTen.Text = row.Cells[1].Value != null ? row.Cells[1].Value.ToString() : "";
                txtEmail.Text = row.Cells[2].Value != null ? row.Cells[2].Value.ToString() : "";
                txtKinhNghiem.Text = row.Cells[3].Value != null ? row.Cells[3].Value.ToString() : "";
                txtLuong.Text = row.Cells[4].Value != null ? row.Cells[4].Value.ToString() : "";

                BoTickTatCaKyNang();
                var dsMaKyNang = candidateBUS.GetSkillIdsByCandidate(cvNo);

                for (int i = 0; i < clbKyNang.Items.Count; i++)
                {
                    Skill sk = clbKyNang.Items[i] as Skill;
                    if (sk != null && dsMaKyNang.Contains(sk.SkillNo))
                    {
                        clbKyNang.SetItemChecked(i, true);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chọn ứng viên: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtHoTen.Text))
                {
                    MessageBox.Show("Vui lòng nhập họ tên ứng viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtHoTen.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
                {
                    MessageBox.Show("Vui lòng nhập địa chỉ Email hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }

                int? soNamKN = null;
                if (!string.IsNullOrWhiteSpace(txtKinhNghiem.Text))
                {
                    if (!int.TryParse(txtKinhNghiem.Text.Trim(), out int kn) || kn < 0)
                    {
                        MessageBox.Show("Số năm kinh nghiệm phải là số nguyên không âm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtKinhNghiem.Focus();
                        return;
                    }
                    soNamKN = kn;
                }

                decimal? mucLuong = null;
                if (!string.IsNullOrWhiteSpace(txtLuong.Text))
                {
                    if (!decimal.TryParse(txtLuong.Text.Trim(), out decimal luong) || luong < 0)
                    {
                        MessageBox.Show("Mức lương mong muốn phải là số hợp lệ không âm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtLuong.Focus();
                        return;
                    }
                    mucLuong = luong;
                }

                List<int> dsKyNangChon = new List<int>();
                foreach (var item in clbKyNang.CheckedItems)
                {
                    Skill sk = item as Skill;
                    if (sk != null)
                    {
                        dsKyNangChon.Add(sk.SkillNo);
                    }
                }

                Candidate uv = new Candidate
                {
                    FullName = txtHoTen.Text.Trim(),
                    EmailAddress = txtEmail.Text.Trim(),
                    WorkExperienceYear = soNamKN,
                    ExpectedSalary = mucLuong
                };

                bool laThemMoi = candidateBUS.SaveOrUpdate(uv, dsKyNangChon);
                LoadDanhSachUngVien();

                var uvVuaLuu = candidateBUS.GetByEmail(uv.EmailAddress);
                dangChonCVNo = uvVuaLuu != null ? uvVuaLuu.CVNo : (int?)null;

                if (laThemMoi)
                {
                    MessageBox.Show("Thêm mới ứng viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Cập nhật thông tin ứng viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu thông tin: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                int? maCanXoa = null;

                if (!string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    var uvTheoEmail = candidateBUS.GetByEmail(txtEmail.Text.Trim());
                    if (uvTheoEmail != null)
                    {
                        maCanXoa = uvTheoEmail.CVNo;
                    }
                }

                if (maCanXoa == null && dangChonCVNo != null)
                {
                    maCanXoa = dangChonCVNo;
                }

                if (maCanXoa == null)
                {
                    MessageBox.Show("Vui lòng chọn ứng viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult ketQua = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa ứng viên này không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (ketQua == DialogResult.Yes)
                {
                    bool thanhCong = candidateBUS.Delete(maCanXoa.Value);
                    if (thanhCong)
                    {
                        LoadDanhSachUngVien();
                        XoaTrangThongTin();
                        MessageBox.Show("Xóa ứng viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy ứng viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa ứng viên: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuTimUngVien_Click(object sender, EventArgs e)
        {
            frmTimUngVien frm = new frmTimUngVien();
            frm.ShowDialog();
        }
    }
}
