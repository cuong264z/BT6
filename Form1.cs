using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BTB6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            QLSinhVien context = new QLSinhVien();
            List<SinhVien> sinhViens = new List<SinhVien>();
            List<Khoa> khoas = new List<Khoa>();
            sinhViens = context.SinhViens.Include("Khoa").ToList();
            khoas = context.Khoas.ToList();
            dataGridView1.DataSource = sinhViens;
            cmbKhoa.DataSource = khoas;
            cmbKhoa.DisplayMember = "TenKhoa";
            cmbKhoa.ValueMember = "MaKhoa";

        }
        private void LoadData()
        {
            using (var context = new QLSinhVien())
            {
                var list = context.SinhViens.Include("Khoa").ToList();
                dataGridView1.DataSource = list;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new QLSinhVien())
                {
                    // Tạo đối tượng sinh viên mới
                    SinhVien sv = new SinhVien()
                    {
                        MaSV = txtMaSV.Text,
                        HoTen = txtHT.Text,
                        NgaySinh = DateTNS.Value,
                        GioiTinh = rabNam.Checked ? "Nam" : "Nữ",
                        MaKhoa =   txtMaK.Text, 
                       
                    };

                    // Thêm vào DbSet và lưu
                    context.SinhViens.Add(sv);
                    context.SaveChanges();

                    MessageBox.Show("Thêm sinh viên thành công!");
                }

                LoadData(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sinh viên: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new QLSinhVien())
                {
                    string mssv = txtMaSV.Text;
                    var sv = context.SinhViens.FirstOrDefault(s => s.MaSV == mssv);

                    if (sv != null)
                    {
                        sv.HoTen = txtHT.Text;
                        sv.NgaySinh = DateTNS.Value;
                        sv.GioiTinh = rabNam.Checked ? "Nam" : "Nữ";
                        sv.MaKhoa = txtMaK.Text;
                        sv.MaKhoa = cmbKhoa.SelectedValue.ToString();

                        context.SaveChanges();
                        MessageBox.Show("Cập nhật thành công!");
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sinh viên cần sửa!");
                    }
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa sinh viên: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new QLSinhVien())
                {
                    string mssv = txtMaSV.Text;
                    var sv = context.SinhViens.FirstOrDefault(s => s.MaSV == mssv);

                    if (sv != null)
                    {
                        context.SinhViens.Remove(sv);
                        context.SaveChanges();
                        MessageBox.Show("Xóa sinh viên thành công!");
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sinh viên để xóa!");
                    }
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sinh viên: " + ex.Message);
            }
        }
    }
}
