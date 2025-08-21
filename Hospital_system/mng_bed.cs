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
    public partial class mng_bed : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        DB_Connection dbcon = new DB_Connection();
        public mng_bed()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            loadward();
            LoadRecord();
        }
        public void LoadRecord()
        {
            int i = 0;
            dataGridView2.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("SELECT * FROM Bed Where CONCAT(ward_no,Bed_no,Description) Like '%" + textBox3.Text + "%'", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i += 1;
                dataGridView2.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString());
            }
            dr.Close();
            cn.Close();



        }

        public void loadward()
        {
            comboBox1.Items.Clear();
            cn.Open();
            cm = new SqlCommand("SELECT Ward_no FROM Ward", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                comboBox1.Items.Add(dr[0].ToString());


            }
            dr.Close();
            cn.Close();
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dataGridView2.Columns[e.ColumnIndex].Name;
            if (colName == "Edit1")
            {


                button1.Enabled = false;
                button2.Enabled = true;

                label6.Text = dataGridView2[1, e.RowIndex].Value.ToString();

                textBox1.Text = dataGridView2[3, e.RowIndex].Value.ToString();
                textBox5.Text = dataGridView2[4, e.RowIndex].Value.ToString();
                comboBox1.Text = dataGridView2[2, e.RowIndex].Value.ToString();

            }
            else if (colName == "Delete1")
            {
                if (MessageBox.Show("Are you sure you want to delete this Bed?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("delete from Bed where B_Id like '" + dataGridView2[1, e.RowIndex].Value.ToString() + "'", cn);

                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("BED has been deleted successfully.", "hms", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRecord();
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure you want to save this bed?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {


                    cn.Open();
                    cm = new SqlCommand("INSERT INTO Bed(ward_no,Bed_no,Description)Values(@ward_no,@Bed_no,@Description)", cn);
                    cm.Parameters.AddWithValue("@ward_no", comboBox1.Text);
                    cm.Parameters.AddWithValue("@Bed_no", textBox1.Text);
                    cm.Parameters.AddWithValue("@Description", textBox5.Text);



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
                if (MessageBox.Show("Are you sure you want to update this Bed?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {


                    cn.Open();
                    cm = new SqlCommand("update Bed set ward_no=@ward_no,Bed_no=@Bed_no,Description=@Description where B_Id like'" + label6.Text + "' ", cn);
                    cm.Parameters.AddWithValue("@ward_no", comboBox1.Text);
                    cm.Parameters.AddWithValue("@Bed_no", textBox1.Text);
                    cm.Parameters.AddWithValue("@Description", textBox5.Text);


                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Bed has been updated successfully.");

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
