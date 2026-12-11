using NEA.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA
{
    public partial class StartupForm : Form
    {
        public StartupForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (LoginForm loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    using (WorkoutScheduleForm workoutScheduleForm = new WorkoutScheduleForm())
                    {
                        workoutScheduleForm.ShowDialog();
                    }
                }
            }

            this.Show();
        }

        private void btnCreateAcount_Click(object sender, EventArgs e)
        {
            using (SignupForm form = new SignupForm())
            {
                this.Hide();

                try
                {
                    form.ShowDialog(this);
                }
                finally
                {
                    this.Show();
                }
            }
        }
    }
}
