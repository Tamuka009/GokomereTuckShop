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
    public partial class SplashForm : Form
    {
        public SplashForm()
        {
            InitializeComponent();
        }

      
        private async void SplashForm_Load_1(object sender, EventArgs e)
        {
            timer1.Start();
            await Task.Run(() =>
            {               
                timer1.Start();
                timer2.Start();
                System.Threading.Thread.Sleep(3000);
            });
            this.Hide();
            Login LoginForm = new Login();
            LoginForm.Show();

           // this.Close();
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            label1.Width += 4;
            if (label1.Width > 780)
            { 
                timer1.Stop();
                timer2.Stop();
            }
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            label16.Text += ".";
            if ((label16.Text).Length>10)
            {
                label16.Text = "Loading";
            }
        }
    }
}
