using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Buoi4
{
    public partial class Form4 : Form
    {
        public string MSNV => txtMSNV.Text.Trim();
        public string TenNV => txtTen.Text.Trim();
        public string LuongCB => txtLuong.Text.Trim();
        public Form4()
        {
            InitializeComponent();
        }

    
     public Form4(string msnv, string tenNV, string luongCB)
        {
            InitializeComponent();
            txtMSNV.Text = msnv;
            txtTen.Text = tenNV;
            txtLuong.Text = luongCB;
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            if (MSNV == "" || TenNV == "" || LuongCB == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(LuongCB, out decimal luong) || luong < 0)
            {
                MessageBox.Show("Lương căn bản phải là số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLuong.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
