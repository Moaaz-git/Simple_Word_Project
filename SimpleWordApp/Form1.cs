using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleWordApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_RTL_Click(object sender, EventArgs e)
        {
            tBOX_MainPage.TextAlign = HorizontalAlignment.Right;
        }

        private void btn_LTR_Click(object sender, EventArgs e)
        {
            tBOX_MainPage.TextAlign = HorizontalAlignment.Left;
        }

        private void btn_Bold_Click(object sender, EventArgs e)
        {
            tBOX_MainPage.Font = new Font(tBOX_MainPage.Font, tBOX_MainPage.Font.Style ^ FontStyle.Bold);
        }

        private void btn_Center_Click(object sender, EventArgs e)
        {
            tBOX_MainPage.TextAlign = HorizontalAlignment.Center;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tBOX_MainPage.Font = new Font(tBOX_MainPage.Font, tBOX_MainPage.Font.Style ^ FontStyle.Italic);
        }

        private void btn_Underline_Click(object sender, EventArgs e)
        {
            tBOX_MainPage.Font = new Font(tBOX_MainPage.Font, tBOX_MainPage.Font.Style ^ FontStyle.Underline);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            tBOX_MainPage.Enabled = tBOX_MainPage.Enabled ^ true;
        }
    }
}
