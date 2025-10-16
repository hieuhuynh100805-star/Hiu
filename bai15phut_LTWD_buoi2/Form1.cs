using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai15phut_LTWD_buoi2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Lấy thông tin từ các control trên form
            string hoTen = textBox1.Text.Trim();
            string ngaySinh = dateTimePicker1.Value.ToString("dd/MM/yyyy");
            string gioiTinh = radioButton1.Checked ? "Nam" : (radioButton2.Checked ? "Nữ" : "Chưa chọn");
            List<string> soThich = new List<string>();
            if (checkBox1.Checked) soThich.Add("Phim Ảnh");
            if (checkBox2.Checked) soThich.Add("Thể Thao");
            if (checkBox3.Checked) soThich.Add("Du Lịch");

            // Ghép thông tin thành chuỗi
            string thongTin = $"Họ Tên: {hoTen}\r\n" +
                              $"Ngày Sinh: {ngaySinh}\r\n" +
                              $"Giới Tính: {gioiTinh}\r\n" +
                              $"Sở Thích: {(soThich.Count > 0 ? string.Join(", ", soThich) : "Không có")}\r\n";

            // Hiển thị thông tin ra MessageBox
            MessageBox.Show(thongTin, "Thông tin đã nhập", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}