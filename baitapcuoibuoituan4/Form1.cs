namespace baitapcuoibuoituan4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                foreach (DataGridViewRow r in dataGridView1.Rows)
                {
                    if (r.Cells[0].Value?.ToString() == frm.MSNV)
                    {
                        MessageBox.Show("Mã nhân viên đã tồn tại!");
                        return;
                    }
                }
                dataGridView1.Rows.Add(frm.MSNV, frm.TenNV, frm.LuongCB);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn nhân viên cần sửa!");
                return;
            }

            DataGridViewRow row = dataGridView1.CurrentRow;
            Form2 frm = new Form2();
            frm.MSNV = row.Cells[0].Value?.ToString() ?? "";
            frm.TenNV = row.Cells[1].Value?.ToString() ?? "";
            frm.LuongCB = row.Cells[2].Value?.ToString() ?? "";
            frm.KhoaMaNV();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                row.Cells[1].Value = frm.TenNV;
                row.Cells[2].Value = frm.LuongCB;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn nhân viên cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
