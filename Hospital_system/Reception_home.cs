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
    public partial class Reception_home : Form
    {
        Login frm;
        public Reception_home(Login slp)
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
            mnag_admission frm = new mnag_admission();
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

        private void button3_Click(object sender, EventArgs e)
        {
            Discharge frm = new Discharge();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            regOut_Patient frm = new regOut_Patient();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            View_patient frm = new View_patient();
            frm.LoadRecord();
            frm.LoadRecord2();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
           stf_profile frm = new stf_profile();
            frm.lbldoctor.Text = lblUsername.Text;
            frm.LoadRecord();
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
