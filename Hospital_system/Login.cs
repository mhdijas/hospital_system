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
    public partial class Login : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        SqlDataReader dr;

        DB_Connection dbcon = new DB_Connection();
        public Login()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string _username = "", _name = "", _role = "";
            try
            {
                bool found = false;
                cn.Open();
                cm = new SqlCommand("Select * from [Users] where UserName = '" + textBox1.Text + "' and Password = '" + textBox2.Text + "'", cn);
                dr = cm.ExecuteReader();
                dr.Read();
                if (dr.HasRows)
                {

                    found = true;
                    _username = dr["username"].ToString();
                    _role = dr["role"].ToString();
                    _name = dr["name"].ToString();
                }
                else
                {
                    found = false;

                }
                dr.Close();
                cn.Close();

                if (found == true)
                {
                    if (_role == "Admin")
                    {
                        MessageBox.Show("Welcome " + _name + "!", "Access Granted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        textBox1.Clear();
                        textBox2.Clear();
                        this.Hide();
                        Form1 main = new Form1(this);
                        main.lblRole.Text = _role;
                        main.lblname.Text = _name;
                        main.lblUsername.Text = _username;
                      

                        main.ShowDialog();
                    }

                    else if (_role == "Doctor")
                    {
                        MessageBox.Show("Welcome " + _name + "!", "Access Granted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        textBox1.Clear();
                        textBox2.Clear();
                        this.Hide();
                        doc_home main = new doc_home(this);
                        main.lblRole.Text = _role;
                        main.lblname.Text = _name;
                        main.lblUsername.Text = _username;
                        main.ShowDialog();
                    }

                    else
                    {
                        MessageBox.Show("Welcome " + _name + "!", "Access Granted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        textBox1.Clear();
                        textBox2.Clear();
                        this.Hide();
                        Reception_home main = new Reception_home(this);
                        main.lblRole.Text = _role;
                        main.lblname.Text = _name;
                        main.lblUsername.Text = _username;
                        main.ShowDialog();

                    }
                }
                else
                {
                    MessageBox.Show("username or password Incorrect", "HMS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox1.Focus();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cn.Close();
            }
        }
    }
}
