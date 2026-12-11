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
    public partial class RepBasedExerciseCard : UserControl
    {
        RepBasedExercise exercise;
        Workout workout;
        int currentSetToComplete = 1;

        public RepBasedExerciseCard(Workout loadedWorkout)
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

        public void LoadExercise(RepBasedExercise loadedExercise)
        {
            exercise = loadedExercise;
            lblExerciseName.Text = exercise.ExerciseName;
            txtExerciseDescription.Text = loadedExercise.ExerciseDescription;

            tablelayoutSets.Controls.Clear();

            int setNumber = 0;
            foreach (Set set in exercise.Sets)
            {
                setNumber++;

                Label label = new Label();
                label.Text = $"Set {setNumber}: {set.Weight}kg, {set.Reps} reps, rest duration {set.RestDuration}s ";
                label.AutoSize = true;
                label.Dock = DockStyle.Fill;
                label.TextAlign = ContentAlignment.MiddleLeft;
                label.Font = new Font("Microsoft Sans Serrif", 12.0f);

                if (set.Completed == CompletionStatus.Completed)
                {
                    label.ForeColor = Color.Green;
                }
                else if (set.Completed == CompletionStatus.Failed)
                {
                    label.ForeColor = Color.Red;
                }

                tablelayoutSets.Controls.Add(label);
            }

            currentSetToComplete = exercise.GetAttemptedSetCount()+1;
            checkSetsRemaining();
        }

        private void checkSetsRemaining()
        {
            lblSetNumber.Text = $"Set {currentSetToComplete}";

            if (currentSetToComplete > exercise.Sets.Length)
            {
                if (exercise.Completed == CompletionStatus.Pending)
                {
                    ProgressAnalysis.RunAlgorithm(exercise, AcountManager.user, AcountManager.user.Settings);
                    exercise.MarkCompleted();
                    workout.CheckWorkoutCompleted();
                }

                DisableExerciseCard();
            }
        }

        private void DisableExerciseCard()
        {
            this.BackColor = SystemColors.Highlight;

            completedButton.Enabled = false;
            failedButton.Enabled = false;
            completedButton.Visible = false;
            failedButton.Visible = false;

            lblSetNumber.Text = $"Attempted";
        }

        private void failedButton_Click(object sender, EventArgs e)
        {
            Set set = exercise.Sets[currentSetToComplete - 1];
            set.MarkFailed();

            currentSetToComplete++;
            LoadExercise(exercise);
        }

        private void completedButton_Click(object sender, EventArgs e)
        {
            Set set = exercise.Sets[currentSetToComplete - 1];
            set.MarkCompleted();

            currentSetToComplete++;
            LoadExercise(exercise);
        }

        private void RepBasedExerciseCard_Load(object sender, EventArgs e)
        {  

        }
    }
}                                                                      
