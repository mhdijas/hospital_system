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
    public partial class Discharge : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        DB_Connection dbcon = new DB_Connection();
        public Discharge()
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
            cm = new SqlCommand("SELECT * FROM Admission Where CONCAT(Name,EntryDate,Ward,Status) Like '%" + textBox3.Text + "%' AND  Status='Admited'", cn);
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
            cm = new SqlCommand("SELECT * FROM Discharge", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i += 1;
                dataGridView2.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString());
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
                try
                {
                    


                        cn.Open();
                        cm = new SqlCommand("INSERT INTO Discharge(App_Id,Name,Ad_date,Dis_Date,Amount)Values(@App_Id,@Name,@Ad_date,@Dis_Date,@Amount)", cn);
                        cm.Parameters.AddWithValue("@App_Id", dataGridView1[1, e.RowIndex].Value.ToString());
                        cm.Parameters.AddWithValue("@Name", dataGridView1[2, e.RowIndex].Value.ToString());
                        cm.Parameters.AddWithValue("@Ad_date", dataGridView1[6, e.RowIndex].Value.ToString());
                    cm.Parameters.AddWithValue("@Amount", "0");
                    cm.Parameters.AddWithValue("@Dis_Date", DateTime.Now.ToString("M/d/yyyy"));
                        



                        cm.ExecuteNonQuery();
                        cn.Close();
                    dischargeFrm frm = new dischargeFrm(this);
                    frm.lblun.Text = dataGridView1[1, e.RowIndex].Value.ToString();

                    frm.ShowDialog();


                }
                catch (Exception ex)
                {

                    MessageBox.Show(ex.Message);
                }

            }
        }
    }
}
