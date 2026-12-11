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
    public partial class WorkoutScheduleForm : Form
    {
        WorkoutSchedule workoutSchedule;
        Dictionary<DayOfWeek, Workout> workouts;
        Workout currentWorkout;
        Button[] workoutButtons;

        public WorkoutScheduleForm()
        {
            InitializeComponent();

            comboboxRegenerationReason.Visible = false;
            lblRegenerationReason.Visible = false;

            workoutSchedule = AcountManager.GetWorkoutSchedule();
            workouts = new Dictionary<DayOfWeek, Workout>();

            workoutButtons = new Button[]
            {
                btnSundayWorkout,
                btnMondayWorkout,
                btnTuesdayWorkout,
                btnWednesdayWorkout,
                btnThursdayWorkout,
                btnFridayWorkout,
                btnSaturdayWorkout
            };

            for (int i = 0; i < workoutButtons.Length; i++)
            {
                workoutButtons[i].Tag = (DayOfWeek)i;
                workoutButtons[i].Click += WorkoutButton_Click;
            }

            UpdateDateLabel();
            UpdateWorkoutScheduleGUI();

            checkedlistboxAvailability.Items.AddRange(ApplicationClock.getDaysOfWeek().Cast<object>().ToArray());

            if (workoutSchedule != null)
            {
                comboboxRegenerationReason.Visible = true;
                lblRegenerationReason.Visible = true;
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)                                                      
        {

        }

        private void lblTimeController_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void Form2_Shown(object sender, EventArgs e)
        {
            
        }

        private void UpdateWorkoutScheduleGUI()
        {
            workouts.Clear();

            foreach (var workoutButton in workoutButtons)
            {
                workoutButton.Text = "Rest";
            }

            if (workoutSchedule != null)
            {
                foreach (var workout in workoutSchedule.GetWorkouts())
                {
                    workouts[workout.Date.DayOfWeek] = workout;

                    workoutButtons[(int)workout.Date.DayOfWeek].Text = workout.Workout_WorkoutType.ToString();
                }
            }
            comboboxRegenerationReason.Visible = workoutSchedule != null;
            lblRegenerationReason.Visible = workoutSchedule != null;

            btnGenerateWorkoutSchedule.Text = workoutSchedule != null ? "Regenerate Workout Schedule" : "Generate Workout Schedule";

            DisplayWorkout(ApplicationClock.GetCurrentDate().DayOfWeek);
        }

        public void ResetWorkoutSchedule()
        {
            workoutSchedule = null;
            UpdateWorkoutScheduleGUI();
        }

        private void DisplayWorkout(DayOfWeek day)
        {
            while (flowLayoutPanelExercises.Controls.Count > 0)
            {
                flowLayoutPanelExercises.Controls[0].Dispose();
            }

            foreach (Button workoutButton in workoutButtons)
            {
                workoutButton.BackColor = SystemColors.InactiveCaption;
            }

            workoutButtons[(int)day].BackColor = Color.Green;

            DateTime selectedDate = ApplicationClock.GetDateFromDayOfWeek(day);

            if (workouts.TryGetValue(day, out Workout workout))
            {
                lblWorkoutDetails.Text = $"{day}: {workout.Workout_WorkoutType}";

                foreach (Exercise exercise in workout.Exercises)
                {
                    if (exercise is RepBasedExercise repBasedExercise)
                    {
                        RepBasedExerciseCard exerciseCard = new RepBasedExerciseCard(workout);
                        exerciseCard.LoadExercise(repBasedExercise);
                        exerciseCard.Enabled = selectedDate == ApplicationClock.GetCurrentDate() & !workout.Completed;
                        flowLayoutPanelExercises.Controls.Add(exerciseCard);
                    }
                    else if (exercise is TimedExercise timedExercise)
                    {
                        TimedExerciseCard exerciseCard = new TimedExerciseCard(workout);
                        exerciseCard.LoadExercise(timedExercise);
                        exerciseCard.Enabled = selectedDate == ApplicationClock.GetCurrentDate() & !workout.Completed;
                        flowLayoutPanelExercises.Controls.Add(exerciseCard);
                    }
                }
            }
            else
            {
                lblWorkoutDetails.Text = $"{day}: Rest";
            }
        }

        private void UpdateDateLabel()
        {
            DateTime date = ApplicationClock.GetCurrentDate();
            lblCurrentDate.Text = date.ToString("dddd, dd MMMM yyyy");
        }

        private void btnNextDay_Click(object sender, EventArgs e)
        {
            ApplicationClock.AdvanceDays(currentWorkout);

            if (ApplicationClock.GetCurrentDate().DayOfWeek == DayOfWeek.Monday)
            {
                ResetWorkoutSchedule();
                comboboxRegenerationReason.Visible = false;
                lblRegenerationReason.Visible = false;
            }

            UpdateDateLabel();
            UpdateWorkoutScheduleGUI();
        }

        public RegenerationReason ConvertRegenerationReasonToEnum(string reason)
        {
            if (reason == "Exercise selection") 
            {
                return RegenerationReason.ExerciseSelection;
            }
            if (reason == "Workout type selection")
            {
                return RegenerationReason.WorkoutTypeSelection;
            }
            if (reason == "Exercise and workout type selection")
            {
                return RegenerationReason.ExerciseWorkoutTypeSelection;
            }
            if (reason == "Change in availability")
            {
                return RegenerationReason.availability;
            }
            return RegenerationReason.notRegeneration;
        } 

        private void btnGenerateWorkoutSchedule_Click(object sender, EventArgs e)
        {
            if (AcountManager.user.Settings != null)
            {
                DayOfWeek[] selectedDays = checkedlistboxAvailability.CheckedItems.Cast<DayOfWeek>().ToArray();

                Dictionary<DateTime, WorkoutType> selectedDates = new Dictionary<DateTime, WorkoutType>();

                if (selectedDays.Length == 0)
                {
                    return;
                }

                foreach (DayOfWeek day in selectedDays)
                {
                    selectedDates[ApplicationClock.GetDateFromDayOfWeek(day)] = default;
                }

                RegenerationReason regenerationReason;
                string regenerationReasonString = comboboxRegenerationReason.SelectedItem != null ? comboboxRegenerationReason.SelectedItem.ToString() : "";

                if (workoutSchedule != null)
                {
                    regenerationReason = ConvertRegenerationReasonToEnum(regenerationReasonString);

                    if (regenerationReason == RegenerationReason.notRegeneration)
                    {
                        return;
                    }
                }
                else
                {
                    regenerationReason = ConvertRegenerationReasonToEnum("non-regneration");
                }

                WorkoutScheduleGeneration.GenerateWorkoutSchedule(AcountManager.user, selectedDates, regenerationReason);
                workoutSchedule = AcountManager.GetWorkoutSchedule();
                UpdateWorkoutScheduleGUI();
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            using (SettingsForm form = new SettingsForm())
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

        private void WorkoutButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            DayOfWeek day = (DayOfWeek)button.Tag;

            DisplayWorkout(day);
        }
    }
}
