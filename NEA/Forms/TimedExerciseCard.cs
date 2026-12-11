using NEA.Models.Entities;
using NEA.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA.Forms
{
    public partial class TimedExerciseCard : UserControl
    {
        TimedExercise exercise;
        Workout workout;
        public TimedExerciseCard(Workout loadedWorkout)
        {
            InitializeComponent();
            workout = loadedWorkout;
        }

        private void lblSetNumber_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public void LoadExercise(TimedExercise loadedExercise)
        {
            exercise = loadedExercise;
            lblExerciseName.Text = exercise.ExerciseName;
            txtExerciseDescription.Text = loadedExercise.ExerciseDescription;

            tablelayoutSets.Controls.Clear();

            if (exercise.Speed != 0)
            {
                Label lblSpeed = createLabelForProperty("Speed", exercise.Speed, "km/h");
                tablelayoutSets.Controls.Add(lblSpeed);
            }
            Label lblDuration = createLabelForProperty("Duration", exercise.Duration, "s");
            tablelayoutSets.Controls.Add(lblDuration);

            Label lblRestDuration = createLabelForProperty("Rest duration", exercise.RestDuration, "s");
            tablelayoutSets.Controls.Add(lblRestDuration);

            bool canAttempt = exercise.Completed == CompletionStatus.Pending  & !workout.Completed;

            completedButton.Enabled = canAttempt;
            failedButton.Enabled = canAttempt;

            if (exercise.Completed == CompletionStatus.Completed)
            {
                this.BackColor = Color.Green;
            }
            else if (exercise.Completed == CompletionStatus.Failed)
            {
                this.BackColor = Color.IndianRed;
            }
            else
            {
                this.BackColor = canAttempt ? SystemColors.GradientActiveCaption : SystemColors.Highlight; ;
            }
        }

        private Label createLabelForProperty(string propertyName, double propertyValue, string units)
        {
            Label label = new Label();
            label.Text = $"{propertyName}: {propertyValue}{units}";
            label.AutoSize = true;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;

            return label;
        }


        private void DisableExerciseCard()
        {
            completedButton.Enabled = false;
            failedButton.Enabled = false;

            if (exercise.Completed == CompletionStatus.Completed)
            {
                this.BackColor = Color.Green;
            }
            else if (exercise.Completed == CompletionStatus.Failed)
            {
                this.BackColor = Color.IndianRed;
            }
        }

        private void markFinished()
        {
            DisableExerciseCard();

            ProgressAnalysis.RunAlgorithm(exercise, AcountManager.user, AcountManager.user.Settings);
            workout.CheckWorkoutCompleted();
        }

        private void failedButton_Click(object sender, EventArgs e)
        {
            exercise.MarkFailed();
            markFinished();
        }

        private void completedButton_Click(object sender, EventArgs e)
        {
            exercise.MarkCompleted();
            markFinished();
        }

        private void RepBasedExerciseCard_Load(object sender, EventArgs e)
        {
        }
    }
}                                                                      
