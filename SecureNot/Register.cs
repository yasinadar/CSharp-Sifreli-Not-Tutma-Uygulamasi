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
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void exit_button_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void minimize_button_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        bool move;
        int mouse_x;
        int mouse_y;

        private void top_panel_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            mouse_x = e.X;
            mouse_y = e.Y;
        }

        private void top_panel_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void top_panel_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - mouse_x, MousePosition.Y - mouse_y);
            }
        }

        private void password_texbox_Enter(object sender, EventArgs e)
        {
            if (password_texbox.Text == " Password")
            {
                password_texbox.Text = "";
                password_texbox.ForeColor = Color.FromArgb(24, 24, 36);
                password_texbox.PasswordChar = '*';
            }
        }

        char? none = null;

        private void password_texbox_Leave(object sender, EventArgs e)
        {
            if (password_texbox.Text == "")
            {
                password_texbox.Text = " Password";
                password_texbox.ForeColor = Color.FromArgb(24, 24, 36);
                password_texbox.PasswordChar = Convert.ToChar(none);
            }
        }

        private void register_button_Click(object sender, EventArgs e)
        {
            if (password_texbox.Text.Length == 6 && Settings1.Default.password == "")
            {
                Settings1.Default.password = password_texbox.Text;
                Settings1.Default.Save();
                MessageBox.Show("Your password has been successfully created.", "Successful!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                Form1 frm1 = new Form1();
                frm1.Show();
            }
            else
            {
                MessageBox.Show("The value you entered is not a 6 digit password or a password has already been created.", "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void password_texbox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
