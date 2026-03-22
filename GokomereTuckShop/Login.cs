using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GokomereTuckShop
{
    public partial class Login : Form
    {
        private readonly string connString = ("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\ACER\\Documents\\PracticesProgramming\\C# work\\PROJECTS\\GokomereTuckShop\\GokomereTuckShop\\SchoolTuckShop.mdf\";Integrated Security=True;Connect Timeout=30");
        private string userName;
        private string password;

        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
         
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (!(TxtUserName.Text == "" | TxtPassword.Text == ""))
            { 
            userName = TxtUserName.Text;
                password = TxtPassword.Text;

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand command = new SqlCommand(
                        "SELECT * " +
                        "FROM UserAccounts " +
                        "WHERE " +
                        "UserName = @UserName " +
                        "AND " +
                        "Password = @Password", conn);
                    command.Parameters.AddWithValue("@UserName", userName);
                    command.Parameters.AddWithValue("@Password", password);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    conn.Close();
                    if (table.Rows.Count > 0)
                    {
                         Form1.TillUser = userName;
                        WelcomeUser welcome = new WelcomeUser();
                        welcome.Show();
                        this.Close();

                    }
                    else
                    {
                        MessageBox.Show("Wrong Cridentials!!");
                    }
                }
            }

        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
