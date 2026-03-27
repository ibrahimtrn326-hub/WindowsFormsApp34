using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp34
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Random rnd = new Random();
            int deger = rnd.Next(0, 4);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        int win = 0;
        int lose = 0;   


        private void button4_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int deger = rnd.Next(0, 4);
            if (deger == 1)
            {
                label1.Text = "beraberlik";
                button1.BackColor=Color.Gray;
            }

            else if (deger == 2)
            {
                label1.Text = "kaybettiniz";
                button2.BackColor = Color.Red;
                lose++;
                label3.Text = lose.ToString();
            }
            else
            {
                label1.Text = "kazandınız"; 
                button3.BackColor = Color.Green;
                win++;
                label2.Text = win.ToString();
            }
           
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int deger = rnd.Next(0, 4);
            if (deger == 1)
            {
                label1.Text = "kazandınız";
                button1.BackColor=Color.Green;
                win++;
              label2.Text = win.ToString(); 
            }
            else if (deger == 2)
            {
                label1.Text = "beraberlik";
                button2.BackColor = Color.Gray;
            }
            else
            {
                label1.Text = "kaybettiniz";
                button3.BackColor = Color.Red;
                lose++;
                label3.Text = lose.ToString();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int deger = rnd.Next(0, 4);
            if (deger == 1)
            {
                label1.Text = "kaybettiniz";
                button1.BackColor=Color.Red;
                lose++;
                label3.Text = lose.ToString();
            }
            else if (deger == 2)
            {
                label1.Text = "kazandınız";
                button2.BackColor = Color.Green;
                win++;
                label2.Text = win.ToString();
            }
            else
            {
                label1.Text = "beraberlik";
                button3.BackColor = Color.Gray;
            }
        }
    }
}