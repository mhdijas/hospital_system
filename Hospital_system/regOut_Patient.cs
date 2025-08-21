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
    public partial class regOut_Patient : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        DB_Connection dbcon = new DB_Connection();
        public regOut_Patient()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());

            LoadRecord();
            loaddoctor();
        }
        public void loaddoctor()
        {
            comboBox3.Items.Clear();
            cn.Open();
            cm = new SqlCommand("SELECT UserName FROM Doctor", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                comboBox3.Items.Add(dr[0].ToString());


            }
            dr.Close();
            cn.Close();
        }
        public void LoadRecord()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("SELECT * FROM outPatient Where CONCAT(FullName,Date,Status) Like '%" + textBox3.Text + "%'", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i += 1;
                dataGridView1.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString());
            }
            dr.Close();
            cn.Close();



        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
        public void clear()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            comboBox1.Text = "";
           
            comboBox3.Text = "";
            
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (colName == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete this Patient?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("delete from outPatient where Id like '" + dataGridView1[1, e.RowIndex].Value.ToString() + "'", cn);

                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Patient has been deleted successfully.", "hms", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRecord();
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string mydate = DateTime.Now.ToString("M/d/yyyy");
            try
            {
                if (MessageBox.Show("Are you sure you want to save this Patient?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {


                    cn.Open();
                    cm = new SqlCommand("INSERT INTO outPatient(FullName,Age,Gender,Address,Date,Email,ContactNo,Doctor,Status)Values(@FullName,@Age,@Gender,@Address,@Date,@Email,@ContactNo,@Doctor,@Status)", cn);
                    cm.Parameters.AddWithValue("@FullName", textBox1.Text);
                    cm.Parameters.AddWithValue("@Age", textBox5.Text);
                    cm.Parameters.AddWithValue("@Gender", comboBox1.Text);

                    cm.Parameters.AddWithValue("@Address", textBox2.Text);
                    cm.Parameters.AddWithValue("@Date", mydate);
                    cm.Parameters.AddWithValue("@Email", textBox4.Text);

                    cm.Parameters.AddWithValue("@ContactNo", textBox6.Text);
                    
                    cm.Parameters.AddWithValue("@Doctor", comboBox3.Text);

                  
                    cm.Parameters.AddWithValue("@Status", "Registered");



                    cm.ExecuteNonQuery();
                    cn.Close();


                    MessageBox.Show("Record has been saved successfully.");

                    LoadRecord();
                    loaddoctor();
                   
                    clear();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            LoadRecord();
        }
    }
}
