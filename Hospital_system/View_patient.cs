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
    public partial class View_patient : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        DB_Connection dbcon = new DB_Connection();
        public View_patient()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
           
        }
        public void LoadRecord()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("SELECT * FROM Admission Where CONCAT(Name,Blood,Doctor) Like '%" + textBox3.Text + "%' ORDER BY EntryDate DESC", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i += 1;
                dataGridView1.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString());
            }
            dr.Close();
            cn.Close();



        }

        public void LoadRecord2()
        {
            int i = 0;
            dataGridView2.Rows.Clear();
            cn.Open();
            cm = new SqlCommand(@"SELECT p.Id, p.FullName, p.Email, p.Address, p.Age, p.Gender, p.ContactNo, 
                             p.Date, p.Doctor AS PatientDoctor, m.Disease, m.medicine, p.Status 
                      FROM outPatient AS p 
                      INNER JOIN Prescription AS m ON m.Patient = p.FullName 
                      WHERE CONCAT(p.FullName, m.Doctor) LIKE @searchText 
                      ORDER BY p.Date DESC", cn);

            // Add parameters to avoid SQL injection
            cm.Parameters.AddWithValue("@searchText", "%" + textBox3.Text + "%");
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i += 1;
                dataGridView2.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString());
            }
            dr.Close();
            cn.Close();



        }

        public void LoadRecorddoc()
        {

            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("SELECT * FROM Admission Where Doctor Like '" + lbldoctor.Text + "' ORDER BY EntryDate DESC", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i += 1;
                dataGridView1.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString());
            }
            dr.Close();
            cn.Close();



        }

        public void LoadRecorddoc2()
        {
            int i = 0;
            dataGridView2.Rows.Clear();
            cn.Open();
            cm = new SqlCommand(@"SELECT p.Id, p.FullName, p.Email, p.Address, p.Age, p.Gender, p.ContactNo, 
                             p.Date, p.Doctor AS PatientDoctor, m.Disease, m.medicine, p.Status 
                      FROM outPatient AS p 
                      INNER JOIN Prescription AS m ON m.Patient = p.FullName 
                      WHERE  m.Doctor LIKE @searchText 
                      ORDER BY p.Date DESC", cn);

            // Add parameters to avoid SQL injection
            cm.Parameters.AddWithValue("@searchText", "" + lbldoctor.Text + "");
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i += 1;
                dataGridView2.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString());
            }
            dr.Close();
            cn.Close();



        }


        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            LoadRecord();
            LoadRecord2();
        }
    }
}
