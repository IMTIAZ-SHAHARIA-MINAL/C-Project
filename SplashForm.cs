using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Metro
{
    public partial class SplashForm : Form
    {
        public SplashForm()
        {
            InitializeComponent();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SplashForm_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void guna2ProgressBar1_ValueChanged(object sender, EventArgs e)
        {

        }

    
        
            int startPoint = 0;

            private void timer1_Tick(object sender, EventArgs e)
            {
                startPoint += 2;
                guna2ProgressBar1.Value = startPoint;
                if (guna2ProgressBar1.Value == 100)
                {
                    guna2ProgressBar1.Value = 0;
                    timer1.Stop();
                    LoginForm login = new LoginForm();
                    login.ShowDialog();
                    this.Hide();
                }
            }

            
        }
    }

    

