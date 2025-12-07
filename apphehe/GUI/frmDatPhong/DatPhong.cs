using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using apphehe.DAL;

namespace apphehe.GUI.frmDatPhong
{
    public partial class DatPhong : Form
    {
        public DatPhong()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void siticoneButton2_Click(object sender, EventArgs e)
        {
            //dataGridView1.DataSource = PhongDAL.Instance.GetPhongTrong(dtpNgayDen.Value,dtpNgayTra.Value,cbcLoaiPhong.SelectedValue.ToString());
        }

        private void cbcLoaiPhong_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void siticoneComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void siticoneDateTimePicker3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void siticoneDateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnTieptuc_Click(object sender, EventArgs e)
        {
            frmChonPhongDat frmChonPhongDat = new frmChonPhongDat();
            frmChonPhongDat.ShowDialog();
        }
    }
}
