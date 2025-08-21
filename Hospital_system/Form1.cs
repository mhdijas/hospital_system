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
    public partial class Form1 : Form
    {
        Login frm;
        public Form1(Login slp)
        {
            InitializeComponent();
            frm = slp;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Login frm = new Login();
            frm.Show();
            this.Dispose();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            mng_block frm = new mng_block();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            mnd_ward frm = new mnd_ward();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            mng_bed frm = new mng_bed();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            mng_Doctors frm = new mng_Doctors();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            mng_staff frm = new mng_staff();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            mng_user frm = new mng_user();
           
           
            frm.ShowDialog();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Change_pw chang = new Change_pw();
            chang.lblun.Text = lblUsername.Text;
            chang.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            View_patient frm = new View_patient();
            frm.LoadRecord();
            frm.LoadRecord2();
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
