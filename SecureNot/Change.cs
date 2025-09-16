using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SecureNot
{
    public partial class Change : Form
    {
        public Change()
        {
            InitializeComponent();
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            textBox2.PasswordChar = '*';

        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            textBox1.PasswordChar = '*';
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox2.Text.Length == 6 && textBox1.Text.Length == 6)
            {
                if (textBox1.Text == Settings1.Default.password)
                {
                    Settings1.Default.password = textBox2.Text;
                    Settings1.Default.Save();
                    MessageBox.Show("Your password has been successfully created.", "Successful!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    MainForm mnf = new MainForm();
                    mnf.Show();

                }
                else
                {
                    MessageBox.Show("The password you entered is not 6 digits or is an incorrect password.", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
            }
            else
            {

                MessageBox.Show("The password you entered is not 6 digits or is an incorrect password.", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm mnf = new MainForm();
            mnf.Show();
        }


    }
}
