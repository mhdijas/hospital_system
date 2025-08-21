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
    public partial class mnag_admission : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        DB_Connection dbcon = new DB_Connection();
        public mnag_admission()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());

            LoadRecord();
            loaddoctor();
            loadward();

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

        public void loadward()
        {
            comboBox4.Items.Clear();
            cn.Open();
            cm = new SqlCommand("SELECT Ward_no FROM Ward", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                comboBox4.Items.Add(dr[0].ToString());


            }
            dr.Close();
            cn.Close();
        }

        public void loadbed()
        {
            comboBox5.Items.Clear();
            cn.Open();
            cm = new SqlCommand("SELECT Bed_no FROM Bed Where ward_no='"+comboBox4.Text+"' AND Status='True'", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                comboBox5.Items.Add(dr[0].ToString());


            }
            dr.Close();
            cn.Close();
        }
        public void LoadRecord()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("SELECT * FROM Admission Where CONCAT(Name,EntryDate,Ward,Status) Like '%" + textBox3.Text + "%'", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i += 1;
                dataGridView1.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString());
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
            if (colName == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete this Addmission?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("delete from Admission where Id like '" + dataGridView1[1, e.RowIndex].Value.ToString() + "'", cn);

                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Addmission has been deleted successfully.", "hms", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRecord();
                }

            }
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadbed();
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
            comboBox2.Text = "";
            comboBox3.Text = "";
            comboBox4.Text = "";
            comboBox5.Text = "";
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string mydate = DateTime.Now.ToString("M/d/yyyy");
            try
            {
                if (MessageBox.Show("Are you sure you want to save this Admission?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {


                    cn.Open();
                    cm = new SqlCommand("INSERT INTO Admission(Name,Age,Gender,Address,EntryDate,Email,Phone_No,Blood,Doctor,Ward,Bed,Status)Values(@Name,@Age,@Gender,@Address,@EntryDate,@Email,@Phone_No,@Blood,@Doctor,@Ward,@Bed,@Status)", cn);
                    cm.Parameters.AddWithValue("@Name", textBox1.Text);
                    cm.Parameters.AddWithValue("@Age", textBox5.Text);
                    cm.Parameters.AddWithValue("@Gender", comboBox1.Text);

                    cm.Parameters.AddWithValue("@Address", textBox2.Text);
                    cm.Parameters.AddWithValue("@EntryDate", mydate );
                    cm.Parameters.AddWithValue("@Email", textBox4.Text);

                    cm.Parameters.AddWithValue("@Phone_No", textBox6.Text);
                    cm.Parameters.AddWithValue("@Blood", comboBox2.Text);
                    cm.Parameters.AddWithValue("@Doctor", comboBox3.Text);

                    cm.Parameters.AddWithValue("@Ward", comboBox4.Text);
                    cm.Parameters.AddWithValue("@Bed", comboBox5.Text);
                    cm.Parameters.AddWithValue("@Status", "Admited");



                    cm.ExecuteNonQuery();
                    cn.Close();


                    cn.Open();
                    cm = new SqlCommand("update Bed set Status='False' where ward_no like '" + comboBox4.Text + "' AND Bed_no like '"+ comboBox5.Text + "' ", cn);
                    


                    cm.ExecuteNonQuery();
                    cn.Close();

                    MessageBox.Show("Record has been saved successfully.");

                    LoadRecord();
                    loaddoctor();
                    loadward();
                    clear();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
    }
}
