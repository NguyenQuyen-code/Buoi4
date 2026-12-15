using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Buoi4
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
    
     private bool TrungMa(string msnv, int boQuaDong)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Index != boQuaDong &&
                    string.Equals(row.Cells[0].Value?.ToString(), msnv, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Form4 frm = new Form4();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (TrungMa(frm.MSNV, -1))
                {
                    MessageBox.Show("MSNV đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                dataGridView1.Rows.Add(frm.MSNV, frm.TenNV, frm.LuongCB);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn nhân viên cần sửa!", "Thông báo");
                return;
            }
            DataGridViewRow row = dataGridView1.CurrentRow;
            Form4 frm = new Form4(
                row.Cells[0].Value?.ToString() ?? "",
                row.Cells[1].Value?.ToString() ?? "",
                row.Cells[2].Value?.ToString() ?? "");
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (TrungMa(frm.MSNV, row.Index))
                {
                    MessageBox.Show("MSNV đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                row.Cells[0].Value = frm.MSNV;
                row.Cells[1].Value = frm.TenNV;
                row.Cells[2].Value = frm.LuongCB;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn nhân viên cần xóa!", "Thông báo");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
