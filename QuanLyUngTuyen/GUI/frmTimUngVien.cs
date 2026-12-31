using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using BUS;
using DAL.Entities;

namespace GUI
{
    public partial class frmTimUngVien : Form
    {
        private readonly JobBUS jobBUS = new JobBUS();
        private readonly SkillBUS skillBUS = new SkillBUS();

        public frmTimUngVien()
        {
            InitializeComponent();
        }

        private void frmTimUngVien_Load(object sender, EventArgs e)
        {
            try
            {
                var dsJob = jobBUS.GetAll();
                cboViTri.DisplayMember = "JobTitle";
                cboViTri.ValueMember = "JobId";
                cboViTri.DataSource = dsJob;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách công việc: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboViTri_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Job job = cboViTri.SelectedItem as Job;
                if (job == null)
                {
                    return;
                }

                txtMoTa.Text = job.JobDescription ?? "";
                txtKinhNghiemYC.Text = job.RequiredExperience.ToString();
                txtMucLuong.Text = job.RequiredMaxSalary.ToString("0.##");

                if (job.Skill != null)
                {
                    txtSkill.Text = job.Skill.SkillName;
                }
                else
                {
                    var sk = skillBUS.GetById(job.RequiredSkillId);
                    txtSkill.Text = sk != null ? sk.SkillName : "";
                }

                dgvUngVienPhuHop.Rows.Clear();
                var dsPhuHop = jobBUS.FindMatchingCandidates(job.JobId);
                foreach (var uv in dsPhuHop)
                {
                    dgvUngVienPhuHop.Rows.Add(
                        uv.CVNo,
                        uv.FullName,
                        uv.EmailAddress,
                        uv.WorkExperienceYear,
                        uv.ExpectedSalary
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc ứng viên: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string DinhDangO(object giaTri, string dauPhanCach)
        {
            string chuoi = giaTri != null ? giaTri.ToString() : "";
            if (dauPhanCach == "," && (chuoi.Contains(",") || chuoi.Contains("\"") || chuoi.Contains("\n")))
            {
                chuoi = "\"" + chuoi.Replace("\"", "\"\"") + "\"";
            }
            return chuoi;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUngVienPhuHop.Rows.Count == 0)
                {
                    MessageBox.Show("Không có ứng viên phù hợp nào để xuất file!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Title = "Lưu danh sách ứng viên phù hợp";
                sfd.Filter = "CSV file (*.csv)|*.csv|Text file (*.txt)|*.txt";
                sfd.FileName = "DanhSachUngVienPhuHop.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    bool laTxt = Path.GetExtension(sfd.FileName).ToLower() == ".txt";
                    string phanCach = laTxt ? "\t" : ",";

                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, new UTF8Encoding(true)))
                    {
                        sw.WriteLine(string.Join(phanCach, new string[]
                        {
                            "CVNo",
                            "Họ Và tên",
                            "Email",
                            "Kinh nghiệm",
                            "Mức lương"
                        }));

                        foreach (DataGridViewRow row in dgvUngVienPhuHop.Rows)
                        {
                            if (row.IsNewRow)
                            {
                                continue;
                            }

                            string dong = string.Join(phanCach, new string[]
                            {
                                DinhDangO(row.Cells[0].Value, phanCach),
                                DinhDangO(row.Cells[1].Value, phanCach),
                                DinhDangO(row.Cells[2].Value, phanCach),
                                DinhDangO(row.Cells[3].Value, phanCach),
                                DinhDangO(row.Cells[4].Value, phanCach)
                            });
                            sw.WriteLine(dong);
                        }
                    }

                    MessageBox.Show("Xuất file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất file: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
