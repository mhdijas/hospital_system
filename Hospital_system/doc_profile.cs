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
    public partial class doc_profile : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        DB_Connection dbcon = new DB_Connection();
        public doc_profile()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());

           
        }
        public void LoadRecord()
        {
           
            cn.Open();
            cm = new SqlCommand("SELECT * FROM Doctor Where UserName  Like '" + lbldoctor.Text + "' ", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                label3.Text = dr[1].ToString();
                label4.Text = dr[2].ToString();
                label6.Text = dr[3].ToString();
                label8.Text = dr[4].ToString();
                label10.Text = dr[5].ToString();
                label12.Text = dr[6].ToString();
                label14.Text = dr[7].ToString();
                label16.Text = dr[8].ToString();
                label18.Text = dr[9].ToString();

            }
            dr.Close();
            cn.Close();



        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
