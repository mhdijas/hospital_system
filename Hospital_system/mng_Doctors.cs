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
    public partial class mng_Doctors : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        DB_Connection dbcon = new DB_Connection();
        public mng_Doctors()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());

            LoadRecord();
        }
        public void LoadRecord()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("SELECT * FROM Doctor Where CONCAT(FullName,UserName,Specialization) Like '%" + textBox3.Text + "%'", cn);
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {


                button1.Enabled = false;
                button2.Enabled = true;

                label6.Text = dataGridView1[1, e.RowIndex].Value.ToString();

                textBox1.Text = dataGridView1[2, e.RowIndex].Value.ToString();
                textBox5.Text = dataGridView1[3, e.RowIndex].Value.ToString();
                textBox7.Text = dataGridView1[4, e.RowIndex].Value.ToString();
                textBox2.Text = dataGridView1[5, e.RowIndex].Value.ToString();
                textBox4.Text = dataGridView1[6, e.RowIndex].Value.ToString();
                comboBox1.Text = dataGridView1[7, e.RowIndex].Value.ToString();
                textBox6.Text = dataGridView1[8, e.RowIndex].Value.ToString();
                textBox8.Text = dataGridView1[9, e.RowIndex].Value.ToString();
                comboBox3.Text = dataGridView1[10, e.RowIndex].Value.ToString();
                

            }
            else if (colName == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete this Doctor?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("delete from Doctor where Id like '" + dataGridView1[1, e.RowIndex].Value.ToString() + "'", cn);

                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Doctor has been deleted successfully.", "hms", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRecord();
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure you want to save this Doctor?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {


                    cn.Open();
                    cm = new SqlCommand("INSERT INTO Doctor(FullName,Email,UserName,Address,Age,Gender,ContactNo,SLMCID,Specialization)Values(@FullName,@Email,@UserName,@Address,@Age,@Gender,@ContactNo,@SLMCID,@Specialization)", cn);
                    cm.Parameters.AddWithValue("@FullName", textBox1.Text);
                    cm.Parameters.AddWithValue("@Email", textBox5.Text);
                    cm.Parameters.AddWithValue("@UserName", textBox7.Text);

                    cm.Parameters.AddWithValue("@Address", textBox2.Text);
                    cm.Parameters.AddWithValue("@Age", textBox4.Text);
                    cm.Parameters.AddWithValue("@Gender", comboBox1.Text);

                    cm.Parameters.AddWithValue("@ContactNo", textBox6.Text);
                    cm.Parameters.AddWithValue("@SLMCID", textBox8.Text);
                    cm.Parameters.AddWithValue("@Specialization", comboBox3.Text);

                    cm.ExecuteNonQuery();
                    cn.Close();


                    cn.Open();
                    cm = new SqlCommand("INSERT INTO [Users](Name,UserName,Password,Role)Values(@Name,@UserName,@Password,@Role)", cn);
                    cm.Parameters.AddWithValue("@Name", textBox1.Text);
                    
                    cm.Parameters.AddWithValue("@UserName", textBox7.Text);

                    cm.Parameters.AddWithValue("@Password", textBox9.Text);
                    cm.Parameters.AddWithValue("@Role", "Doctor");
                    

                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Record has been saved successfully.");

                    LoadRecord();

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure you want to update this Doctor?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {


                    cn.Open();
                    cm = new SqlCommand("update Doctor set FullName=@FullName,Email=@Email,Address=@Address,Age=@Age,Gender=@Gender,ContactNo=@ContactNo,SLMCID=@SLMCID,Specialization=@Specialization where Id like'" + label6.Text + "' ", cn);
                    cm.Parameters.AddWithValue("@FullName", textBox1.Text);
                    cm.Parameters.AddWithValue("@Email", textBox5.Text);
                   

                    cm.Parameters.AddWithValue("@Address", textBox2.Text);
                    cm.Parameters.AddWithValue("@Age", textBox4.Text);
                    cm.Parameters.AddWithValue("@Gender", comboBox1.Text);

                    cm.Parameters.AddWithValue("@ContactNo", textBox6.Text);
                    cm.Parameters.AddWithValue("@SLMCID", textBox8.Text);
                    cm.Parameters.AddWithValue("@Specialization", comboBox3.Text);

                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Doctor has been updated successfully.");

                    LoadRecord();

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
