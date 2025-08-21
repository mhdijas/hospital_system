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
    public partial class Dashboard : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;
        DB_Connection dbcon = new DB_Connection();
        public Dashboard()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());

            LoadRecord1();
            LoadRecord2();
            LoadRecord3();
            LoadRecord4();
            LoadRecord5();
            LoadRecord6();
            chartload();


        }

        public void chartload()
        {
           
            chart1.Series["Wards"].Points.AddXY("1", label3.Text);
            chart1.Series["Beds"].Points.AddXY("2", label4.Text);
            chart1.Series["Doctors"].Points.AddXY("3", label6.Text);
            chart1.Series["Staffs"].Points.AddXY("4", label8.Text);
            chart1.Series["In Patient"].Points.AddXY("5", label10.Text);
            chart1.Series["Out Patient"].Points.AddXY("6", label12.Text);
        }
             

        public void LoadRecord1()
        {

            cn.Open();
            cm = new SqlCommand("SELECT COUNT(W_Id) FROM Ward", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                label3.Text = dr[0].ToString();
            }
            dr.Close();
            cn.Close();

        }

        public void LoadRecord2()
        {

            cn.Open();
            cm = new SqlCommand("SELECT COUNT(B_Id) FROM Bed", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                label4.Text = dr[0].ToString();
            }
            dr.Close();
            cn.Close();

        }

        public void LoadRecord3()
        {

            cn.Open();
            cm = new SqlCommand("SELECT COUNT(Id) FROM Doctor", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                label6.Text = dr[0].ToString();
            }
            dr.Close();
            cn.Close();

        }

        public void LoadRecord4()
        {

            cn.Open();
            cm = new SqlCommand("SELECT COUNT(Id) FROM Receptionist", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                label8.Text = dr[0].ToString();
            }
            dr.Close();
            cn.Close();

        }

        public void LoadRecord5()
        {

            cn.Open();
            cm = new SqlCommand("SELECT COUNT(Id) FROM Admission", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                label10.Text = dr[0].ToString();
            }
            dr.Close();
            cn.Close();

        }

        public void LoadRecord6()
        {

            cn.Open();
            cm = new SqlCommand("SELECT COUNT(Id) FROM outPatient", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                label12.Text = dr[0].ToString();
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
