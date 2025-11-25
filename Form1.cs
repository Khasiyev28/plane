using System.Windows.Forms;
using System;

namespace Plane_Simulator
{
    public partial class Form1 : Form
    {
        bool isOn = false;
        int speed = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            light.Visible = false;
        }

        private void ControlAction()
        {
            if (!isOn)
            {
                MessageBox.Show("Əvvəlcə təyyarəni işə salın!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void landing_prep_Click(object sender, EventArgs e)
        {
            ControlAction();
        }

        private void turbulence_Click(object sender, EventArgs e)
        {
            ControlAction();
        }

        private void belts_Click(object sender, EventArgs e)
        {
            ControlAction();
        }

        private void thanks_Click(object sender, EventArgs e)
        {
            ControlAction();
        }

        private void beep_Click(object sender, EventArgs e)
        {
            ControlAction();
        }

        private void forward_Click(object sender, EventArgs e)
        {
            if (isOn)
            {
                timer1.Start();
            }
            else
            {
                MessageBox.Show("Əvvəlcə təyyarəni işə salın!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void stop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            speed = 0;
        }

        private void power_Click(object sender, EventArgs e)
        {
            isOn = !isOn;
            light.Visible = isOn;

            if (!isOn)
            {
                timer1.Stop();
                speed = 0;
            }
        }

        private void exit_Click(object sender, EventArgs e)
        {
            if (isOn)
            {
                MessageBox.Show("Əvvəlcə təyyarəni söndürün!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show("Yeni oyuna başlamaq istəyirsiniz?", "New game", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                plane.Top = 431;
                light.Top = 371;
                speed = 0;
            }
            else
            {
                DialogResult d = MessageBox.Show("Tətbiqdən çıxmaq istədiyinizdən əminsiniz?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (d == DialogResult.Yes)
                {
                    Close();
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            speed++;

            int newLightTop = light.Top - speed;
            int newPlaneTop = plane.Top - speed;

            if (newLightTop <= 0)
            {
                light.Top = 0;
                plane.Top = 60;
                timer1.Stop();
                speed = 0;
            }
            else
            {
                plane.Top = newPlaneTop;
                light.Top = newLightTop;
            }
        }
    }
}