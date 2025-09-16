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
    public partial class MainForm : Form
    {
        
        public MainForm()
        {
            InitializeComponent();
        }

        private void exit_button_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void maximize_button_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
            }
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
            if (this.WindowState == FormWindowState.Normal)
            {
                if (move)
                {
                    this.SetDesktopLocation(MousePosition.X - mouse_x, MousePosition.Y - mouse_y);
                }
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Change chng = new Change();
            chng.Show();
        }


        private void notbox1_Click(object sender, EventArgs e)
        {
            

            if (notbox1.ReadOnly)
            {
                label1.Text = "Note Side 1";

                notbox1.BackColor = Color.FromArgb(9, 5, 13);
                notbox2.BackColor = Color.White;
                notbox3.BackColor = Color.White;

                notbox1.ForeColor = Color.White;
                notbox2.ForeColor = Color.FromArgb(24, 24, 36);
                notbox3.ForeColor = Color.FromArgb(24, 24, 36);

                textBox1.Visible = true;
                textBox2.Visible = false;
                textBox3.Visible = false;
            }

            
        }

        private void notbox2_Click(object sender, EventArgs e)
        {
            if (notbox2.ReadOnly)
            {
                label1.Text = "Note Side 2";

                notbox1.BackColor = Color.White;
                notbox2.BackColor = Color.FromArgb(9, 5, 13);
                notbox3.BackColor = Color.White;

                notbox1.ForeColor = Color.FromArgb(24, 24, 36);
                notbox2.ForeColor = Color.White;
                notbox3.ForeColor = Color.FromArgb(24, 24, 36);

                textBox1.Visible = false;
                textBox2.Visible = true;
                textBox3.Visible = false;
            }
            
            
        }

        private void notbox3_Click(object sender, EventArgs e)
        {
            if (notbox3.ReadOnly)
            {
                label1.Text = "Note Side 3";

                notbox1.BackColor = Color.White;
                notbox2.BackColor = Color.White;
                notbox3.BackColor = Color.FromArgb(9, 5, 13);

                notbox1.ForeColor = Color.FromArgb(24, 24, 36);
                notbox2.ForeColor = Color.FromArgb(24, 24, 36);
                notbox3.ForeColor = Color.White;

                textBox1.Visible = false;
                textBox2.Visible = false;
                textBox3.Visible = true;
            }

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (Settings1.Default.tema == false)
            {
                darkcheckbox.Checked = true;
                
                
            }
            else
            {
                lightcheckbox.Checked = true;

                
            }
    
            
            label1.Text = "Note Side 1";
            notbox1.BackColor = Color.FromArgb(9, 5, 13);
            notbox1.ForeColor = Color.White;
            textBox1.Visible = true;
            textBox2.Visible = false;
            textBox3.Visible = false;

            notbox1.ReadOnly = true;
            notbox2.ReadOnly = true;
            notbox3.ReadOnly = true;

            textBox1.Text = Settings1.Default.notesave1;
            textBox2.Text = Settings1.Default.notesave2;
            textBox3.Text = Settings1.Default.notesave3;

            notbox1.Text = Settings1.Default.notname1;
            notbox2.Text = Settings1.Default.notname2;
            notbox3.Text = Settings1.Default.notname3;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Settings1.Default.notesave1 = textBox1.Text;
            Settings1.Default.Save();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            Settings1.Default.notesave2 = textBox2.Text;
            Settings1.Default.Save();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            Settings1.Default.notesave3 = textBox3.Text;
            Settings1.Default.Save();
        }

        private void changebutton1_Click(object sender, EventArgs e)
        {
            if (notbox1.ReadOnly)
            {
                changebutton1.BackColor = Color.FromArgb(24, 24, 36);


                notbox1.ReadOnly = false;

            }
            else
            {
                changebutton1.BackColor = Color.White;


                notbox1.ReadOnly = true;

            }
        }

        private void changebutton2_Click(object sender, EventArgs e)
        {
            if (notbox2.ReadOnly)
            {
                changebutton2.BackColor = Color.FromArgb(24, 24, 36);


                notbox2.ReadOnly = false;
            }
            else
            {
                changebutton2.BackColor = Color.White;


                notbox2.ReadOnly = true;

            }
        }

        private void changebutton3_Click(object sender, EventArgs e)
        {
            if (notbox3.ReadOnly)
            {
                changebutton3.BackColor = Color.FromArgb(24, 24, 36);


                notbox3.ReadOnly = false;
            }
            else
            {
                changebutton3.BackColor = Color.White;


                notbox3.ReadOnly = true;

            }
        }

        private void notbox1_TextChanged(object sender, EventArgs e)
        {
            Settings1.Default.notname1 = notbox1.Text;
            Settings1.Default.Save();
        }

        private void notbox2_TextChanged(object sender, EventArgs e)
        {
            Settings1.Default.notname2 = notbox2.Text;
            Settings1.Default.Save();
        }

        private void notbox3_TextChanged(object sender, EventArgs e)
        {
            Settings1.Default.notname3 = notbox3.Text;
            Settings1.Default.Save();
        }

        private void lightcheckbox_Click(object sender, EventArgs e)
        {
            lightcheckbox.Checked = true;
        }

        private void darkcheckbox_Click(object sender, EventArgs e)
        {
            darkcheckbox.Checked = true;
        }

        private void darkcheckbox_CheckedChanged(object sender, EventArgs e)
        {
            if (darkcheckbox.Checked)
            {
                lightcheckbox.Checked = false;
            }
            else
            {
                lightcheckbox.Checked = false;

            }

            main_panel.BackColor = Color.FromArgb(24, 24, 36);

            textBox1.BackColor = Color.FromArgb(24, 24, 36);
            textBox1.ForeColor = Color.White;
            textBox2.BackColor = Color.FromArgb(24, 24, 36);
            textBox2.ForeColor = Color.White;
            textBox3.BackColor = Color.FromArgb(24, 24, 36);
            textBox3.ForeColor = Color.White;

            Settings1.Default.tema = false;
            Settings1.Default.Save();
        }

        private void lightcheckbox_CheckedChanged(object sender, EventArgs e)
        {
            if (lightcheckbox.Checked)
            {
                darkcheckbox.Checked = false;
            }
            else
            {
                darkcheckbox.Checked = false;

            }

            main_panel.BackColor = Color.White;

            textBox1.BackColor = Color.White;
            textBox1.ForeColor = Color.Black;
            textBox2.BackColor = Color.White;
            textBox2.ForeColor = Color.Black;
            textBox3.BackColor = Color.White;
            textBox3.ForeColor = Color.Black;

            Settings1.Default.tema = true;
            Settings1.Default.Save();
            
        }

        private void panelclosebutton_Click(object sender, EventArgs e)
        {
            if (panel3.Visible)
            {
                panel1.Size = new Size(34, 534);
                //panelclosebutton.Location = new Point(10, 251);
                panel2.Size = new Size(1044, 528);
                panel2.Location = new Point(40, 31);

                /*
                notbox1.Visible = false;
                notbox2.Visible = false;
                notbox3.Visible = false;
                changebutton1.Visible = false;
                changebutton2.Visible = false;
                changebutton3.Visible = false;
                label2.Visible = false;
                darkcheckbox.Visible = false;
                lightcheckbox.Visible = false;
                button1.Visible = false;
                */

                panel3.Visible = false;
                panel4.Visible = false;
            }
            else
            {
                panel1.Size = new Size(212, 534);
                //panelclosebutton.Location = new Point(188, 251);
                panel2.Size = new Size(866, 528);
                panel2.Location = new Point(218, 31);

                /*
                notbox1.Visible = true;
                notbox2.Visible = true;
                notbox3.Visible = true;
                changebutton1.Visible = true;
                changebutton2.Visible = true;
                changebutton3.Visible = true;
                label2.Visible = true;
                darkcheckbox.Visible = true;
                lightcheckbox.Visible = true;
                button1.Visible = true;
                */

                panel3.Visible = true;
                panel4.Visible = true;
            }
        }
    }
}
