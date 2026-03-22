using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GokomereTuckShop
{
    public partial class WelcomeUser : Form
    {
        public WelcomeUser()
        {
            InitializeComponent();
        }

        private async void WelcomeUser_Load(object sender, EventArgs e)
        {
            TxtUser.Text = Form1.TillUser;
            await Task.Run(() =>
            {
                System.Threading.Thread.Sleep(2000);
            });
            this.Hide();
            Form1 form = new Form1();
            form.Show();
            this.Close();
        }
    }
}
