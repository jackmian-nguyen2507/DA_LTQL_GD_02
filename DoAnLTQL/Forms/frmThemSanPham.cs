using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Data;

namespace QuanLyQuanCaPhe.Forms
{
    public partial class frmThemSanPham : Form
    {
        string imagesFolder = Path.Combine(Application.StartupPath, "images");
        string fileName = "";
        string selectedImageName = "";
        public frmThemSanPham()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            QLCPDbContext context = new QLCPDbContext();

            SanPham sp = new SanPham();

            sp.MaSP = txtMaSP.Text;
            sp.TenSP = txtTenSP.Text;
            sp.LoaiSP = cboLoaiSP.Text;
            sp.DonGia = decimal.Parse(numDonGia.Text);
            sp.TrangThai = "Còn bán";

            sp.ImagePath = fileName;   // lưu tên ảnh

            context.SanPham.Add(sp);
            context.SaveChanges();

            MessageBox.Show("Thêm sản phẩm thành công!");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Chọn hình ảnh sản phẩm";
            openFileDialog.Filter = "Tập tin hình ảnh|*.jpg;*.jpeg;*.png;*.gif;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileName(openFileDialog.FileName);

                string fileSavePath = Path.Combine(imagesFolder, fileName);

                File.Copy(openFileDialog.FileName, fileSavePath, true);

                picHinhAnh.Image = Image.FromFile(fileSavePath);

                selectedImageName = fileName; // lưu để insert vào DB
            }
        }
    }
}
