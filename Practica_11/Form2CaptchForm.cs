using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica_11
{
    public partial class Form2CaptchForm : Form
    {
        public Form2CaptchForm()
        {
            InitializeComponent();
        }

        private string Captch;

        private void CreateCaptch()
        {
            timer1.Stop();

            string combination = "012345ДМН" + "ОПРСоъыьэюя";
            Captch = null;
            Random random = new Random();
            for (int i = 0; i < 5; i++) 
                Captch += combination[random.Next(combination.Length)];
            label1.Text = Captch;
            timer1.Start();
        }

        private void Form2CaptchForm_Load(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void textBox_TextChanged(object sender, EventArgs e)
        {
            if (textBox.Text == Captch)
                Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            CreateCaptch();
        }
    }
}
