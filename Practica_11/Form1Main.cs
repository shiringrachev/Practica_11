using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Practica_11.FolderModel;

namespace Practica_11
{
    public partial class Form1Main : Form
    {
        public Form1Main()
        {
            InitializeComponent();
        }

        private void buttonSing_Click(object sender, EventArgs e)
        {
            if (new ModelEF().Users.Any(x =>
            x.Login == textBoxLogin.Text &&
            x.Password == textBoxPassword.Text))
            {
                MessageBox.Show("найден");
                return;
            }
            MessageBox.Show("не найден, пройдите проверку Captcha");
            new Form2CaptchForm().ShowDialog();
        }
    }
}
