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
    public partial class Prescriptionfrm : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        DB_Connection dbcon = new DB_Connection();
        
        public Prescriptionfrm()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure you want to save Prescription", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    if (lblun.Text != "")
                    {
                        cn.Open();
                        cm = new SqlCommand("update Admission set Desease=@Disease,presc=@presc where Id like'" + lblun.Text + "' ", cn);
                        cm.Parameters.AddWithValue("@Disease", textBox1.Text);
                        cm.Parameters.AddWithValue("@presc", textBox2.Text);



                        cm.ExecuteNonQuery();
                        cn.Close();

                        Doc_prescription prf = new Doc_prescription();
                        prf.LoadRecord();
                    }
                    else if(lblpw.Text!="")
                    {
                        cn.Open();
                        cm = new SqlCommand("INSERT INTO Prescription(Patient,Date,Doctor,Disease,medicine)Values(@Patient,@Date,@Doctor,@Disease,@medicine)", cn);
                        cm.Parameters.AddWithValue("@Patient", lblpw.Text);
                        cm.Parameters.AddWithValue("@Date", DateTime.Now.ToString("dd/MM/yyyy"));
                        cm.Parameters.AddWithValue("@Doctor", lbldoc.Text);
                        cm.Parameters.AddWithValue("@Disease", textBox1.Text);
                        cm.Parameters.AddWithValue("@medicine", textBox2.Text);


                        cm.ExecuteNonQuery();
                        cn.Close();

                        doc_outpatient opto = new doc_outpatient();
                        opto.LoadRecord2();
                        opto.LoadRecord();

                    }
                    MessageBox.Show("Prescription Updated successfully.");

                   

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
