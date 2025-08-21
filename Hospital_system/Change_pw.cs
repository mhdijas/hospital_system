using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Hospital_system
{
    public partial class Change_pw : Form
    {
        
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        DB_Connection dbcon = new DB_Connection();
        public Change_pw()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            
            LoadRecord();
        }
        public void LoadRecord()
        {


            cn.Open();
            cm = new SqlCommand("select password from [Users] where UserName like '" + lblun.Text + "' ", cn);
            dr = cm.ExecuteReader();
            if (dr.HasRows)
            {
                lblpw.Text = dr[0].ToString();
            }
            dr.Close();
            cn.Close();




        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == lblpw.Text)
            {
                if (textBox2.Text == textBox3.Text)
                {
                    if (MessageBox.Show("Are you sure you want to Change Password?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        cn.Open();
                        cm = new SqlCommand("Update [Users] set Password='" + textBox3.Text + "' where UserName like '" + lblun.Text + "'", cn);

                        cm.ExecuteNonQuery();
                        cn.Close();


                        MessageBox.Show("Password Changed successfully.", "hms", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRecord();
                    }
                }
                else
                {
                    MessageBox.Show("Password Does not Match");
                }
            }
            else
            {
                MessageBox.Show("Input Correct Old password");
            }
        }
    }
}
