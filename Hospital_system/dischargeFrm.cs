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
    public partial class dischargeFrm : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        DB_Connection dbcon = new DB_Connection();
        Discharge fdis;
        public dischargeFrm(Discharge frdis)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            fdis = frdis;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                if (MessageBox.Show("Are you sure you want to Discharge?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {


                    cn.Open();
                    cm = new SqlCommand("update Discharge set Amount=@Amount,Note=@Note where App_Id like'" + lblun.Text + "' ", cn);
                    cm.Parameters.AddWithValue("@Amount", textBox1.Text);
                    cm.Parameters.AddWithValue("@Note", textBox2.Text);
                    


                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Discharged successfully.");

                    fdis.LoadRecord2();
                    fdis.LoadRecord();

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
    }
}
