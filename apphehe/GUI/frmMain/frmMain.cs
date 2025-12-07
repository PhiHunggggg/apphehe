using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraBars;
using apphehe.GUI.frmMain;
using apphehe.GUI.frmDatPhong;

namespace apphehe
{
    public partial class frmMain : DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm
    {
        public frmMain()
        {
            InitializeComponent();
        }
        private Form currentFormChild;

        private void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            mainForm.Controls.Add(childForm);
            mainForm.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void accordionControlElement4_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Login());
        }

        private void accordionControlElement1_Click(object sender, EventArgs e)
        {

        }

        private void accordionContentContainer1_Click(object sender, EventArgs e)
        {

        }

        private void accordionControlElement3_Click(object sender, EventArgs e)
        {

        }

        private void btnDatPhong_Click(object sender, EventArgs e)
        {
            OpenChildForm(new DatPhong());
        }

        private void accordionControlElement1_Click_1(object sender, EventArgs e)
        {

        }

        private void accordionControlElement3_Click_1(object sender, EventArgs e)
        {

        }

        private void accordionControlElement4_Click_1(object sender, EventArgs e)
        {

        }

        private void accordionControlElement5_Click(object sender, EventArgs e)
        {

        }

        private void accordionControlElement7_Click(object sender, EventArgs e)
        {

        }
    }
}
