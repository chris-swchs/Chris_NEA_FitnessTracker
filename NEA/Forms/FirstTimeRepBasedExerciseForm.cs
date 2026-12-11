using NEA.Models.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NEA.Services;

namespace NEA.Forms
{
    public partial class FirstTimeRepBasedExerciseForm : Form
    {
        private RepBasedExercise Exercise;
        private int MinReps;
        private int MaxReps;
        private int NumberOfSets;
        private double weight;
        private int reps;
        private Set[] targets;

        public FirstTimeRepBasedExerciseForm(RepBasedExercise exercise, int maxReps, int minReps, int sets)
        {
            InitializeComponent();
            this.FormClosing += PreventClosing;

            Exercise = exercise;
            MinReps = minReps;
            MaxReps = maxReps;
            NumberOfSets = sets;

            lblExerciseName.Text = exercise.ExerciseName;
            lblExerciseDescription.Text = exercise.ExerciseDescription;

            lblSelectedReps.Text = $"Estimated / current reps (must be between {MinReps}-{MaxReps})";
        }


        private bool ValidateInputs()
        {
            if (!double.TryParse(txtSelectedWeight.Text, out weight))
            {
                return false;
            }
            if (!int.TryParse(txtSelectedReps.Text, out reps))
            {
                return false;
            }
            if (double.IsNaN(weight) || double.IsInfinity(weight) || weight < 0)
            {
                return false;
            }
            if (reps < MinReps || reps > MaxReps || reps <= 0)
            {
                return false;
            }
            if (NumberOfSets <= 0)
            {
                return false;
            }

            return true;
        }

        public Set[] GetTargets()
        {
            return targets;
        }

        public Set[] GenerateTargets()
        {
            UserSettings settings = AcountManager.user.Settings;

            int restDuration = ProgressAnalysis.CalculateRestDuration(settings.Age, reps, 0, settings.PreferredTrainingIntensity);

            Set[] newSets = new Set[NumberOfSets];

            for (int i = 0; i < NumberOfSets; i++)
            {
                newSets[i] = new Set(weight, reps, restDuration);
            }

            return newSets;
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
