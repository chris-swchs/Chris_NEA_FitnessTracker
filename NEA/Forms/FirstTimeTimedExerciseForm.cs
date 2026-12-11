using NEA.Models.Entities;
using NEA.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA.Forms
{
    public partial class FirstTimeTimedExerciseForm : Form
    {
        private TimedExercise Exercise;
        private double speed;
        private int duration;
        private bool speedBased;
        private TimedExercise targets;

        public FirstTimeTimedExerciseForm(TimedExercise exercise)
        {
            InitializeComponent();
            this.FormClosing += PreventClosing;

            Exercise = exercise;
            speedBased = exercise.Speed != 0;

            lblExerciseName.Text = exercise.ExerciseName;
            lblExerciseDescription.Text = exercise.ExerciseDescription;

            lblSelectedDuration.Text = "Estimated / current duration (seconds)";

            lblSelectedSpeed.Visible = speedBased;
            txtSelectedSpeed.Visible = speedBased;
        }

        private bool ValidateInputs()
        {
            if (!int.TryParse(txtSelectedDuration.Text, out duration))
            {
                return false;
            }
            if (duration <= 0)
            {
                return false;
            }

            if (speedBased)
            {
                if (!double.TryParse(txtSelectedSpeed.Text, out speed))
                {
                    return false;
                }
                if (double.IsNaN(speed) || double.IsInfinity(speed) || speed <= 0)
                {
                    return false;
                }
            }
            else
            {
                speed = 0;
            }

            return true;
        }

        public TimedExercise GetTargets()
        {
            return targets;
        }

        public TimedExercise GenerateTargets()
        {
            UserSettings settings = AcountManager.user.Settings;

            Exercise.Speed = speed;
            Exercise.Duration = duration;
            Exercise.RestDuration = ProgressAnalysis.CalculateRestDuration(settings.Age, 0, duration, settings.PreferredTrainingIntensity);

            return Exercise;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                MessageBox.Show("Please enter valid exercise details.");
                return;
            }

            targets = GenerateTargets();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void PreventClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing & this.DialogResult != DialogResult.OK)
            {
                e.Cancel = true;
            }
        }
    }
}