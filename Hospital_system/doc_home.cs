using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_system
{
    public partial class doc_home : Form
    {
        Login frm;
        public doc_home(Login slp)
        {
            InitializeComponent();
            frm = slp;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Change_pw chang = new Change_pw();
            chang.lblun.Text = lblUsername.Text;
            chang.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Doc_prescription frm = new Doc_prescription();
            frm.lbldoctor.Text = lblname.Text;
            frm.LoadRecord();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            doc_outpatient frm = new doc_outpatient();
            frm.lbldoctor1.Text = lblname.Text;
            frm.LoadRecord();
            frm.LoadRecord2();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Login frm = new Login();
            frm.Show();
            this.Dispose();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            doc_profile frm = new doc_profile();
            frm.lbldoctor.Text = lblUsername.Text;
            frm.LoadRecord();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            View_patient frm = new View_patient();
            frm.lbldoctor.Text = lblUsername.Text;
            frm.LoadRecorddoc();
            frm.LoadRecorddoc2();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard frm = new Dashboard();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }
    }
}
