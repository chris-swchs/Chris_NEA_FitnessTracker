using NEA.Models.Entities;
using NEA.Models.LinkedLists;
using NEA.Properties;
using NEA.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NEA.Forms
{
    public partial class SettingsForm : Form
    {
        UserSettings settings;

        Goal primaryGoal;
        Goal secondaryGoal;
        int age;
        ExperienceLevel experienceLevel;
        int preferredSessionDuration;
        int preferredTrainingDays;
        double motivationDisciplineInterpolation;
        Frequency preferredTrainingIntensity;
        double compoundIsolationInterpolation;
        Difficulty preferredWorkoutDifficulty;
        Frequency cardioPreference;
        MainMuscleGroup mainMuscleGroupPriority;
        CustomLinkedList<Equipment> availableEquipment = new CustomLinkedList<Equipment>();

        public SettingsForm()
        {
            InitializeComponent();
            lblError.Visible = true;

            comboboxPrimaryGoal.DataSource = Enum.GetValues(typeof(Goal));
            comboBoxSecondaryGoal.DataSource = Enum.GetValues(typeof(Goal));
            comboboxExperiencelevel.DataSource = Enum.GetValues(typeof(ExperienceLevel));
            comboboxPreferredTrainingIntensity.DataSource = Enum.GetValues(typeof(Frequency));
            comboboxPreferredWorkoutDifficulty.DataSource = Enum.GetValues(typeof(Difficulty));
            comboboxCardioPreference.DataSource = Enum.GetValues(typeof(Frequency));
            comboboxMainMuscleGroupPriority.DataSource = Enum.GetValues(typeof(MainMuscleGroup));
            checkedlistboxAvailableEquipment.Items.AddRange(Enum.GetValues(typeof(Equipment)).Cast<object>().ToArray());

            for (int i = 1; i <= 7; i++)
            {
                comboboxPreferredTrainingDays.Items.Add(i);
            }

            settings = AcountManager.user.Settings;
            DisplaySettings();
        }

        private void DisplaySettings()
        {
            primaryGoal = settings.PrimaryGoal;
            secondaryGoal = settings.SecondaryGoal;
            age = settings.Age;
            experienceLevel = settings.ExperienceLevel;
            preferredSessionDuration = settings.PreferredSessionDuration;
            preferredTrainingDays = settings.PreferredTrainingDays;
            motivationDisciplineInterpolation = settings.MotivationDisciplineInterpolation;
            preferredTrainingIntensity = settings.PreferredTrainingIntensity;
            compoundIsolationInterpolation = settings.CompoundIsolationInterpolation;
            preferredWorkoutDifficulty = settings.PreferredWorkoutDifficulty;
            cardioPreference = settings.CardioPreference;
            mainMuscleGroupPriority = settings.MainMuscleGroupPriority;

            comboboxPrimaryGoal.SelectedItem = settings.PrimaryGoal;
            comboBoxSecondaryGoal.SelectedItem = settings.SecondaryGoal;
            comboboxExperiencelevel.SelectedItem = settings.ExperienceLevel;
            comboboxPreferredTrainingIntensity.SelectedItem = settings.PreferredTrainingIntensity;
            comboboxPreferredWorkoutDifficulty.SelectedItem = settings.PreferredWorkoutDifficulty;
            comboboxCardioPreference.SelectedItem = settings.CardioPreference;
            comboboxMainMuscleGroupPriority.SelectedItem = settings.MainMuscleGroupPriority;
            comboboxPreferredTrainingDays.SelectedItem = settings.PreferredTrainingDays;

            txtAge.Text = settings.Age.ToString();
            txtPreferredSessionDuration.Text = settings.PreferredSessionDuration.ToString();

            trackbarCompoundIsolationInterpolation.Value = Convert.ToInt32(settings.CompoundIsolationInterpolation * 100);
            trackbarMotivationDisciplineInterpolation.Value = Convert.ToInt32(settings.MotivationDisciplineInterpolation * 100);

            for (int i = 0; i < checkedlistboxAvailableEquipment.Items.Count; i++)
            {
                Equipment equipment = (Equipment)checkedlistboxAvailableEquipment.Items[i];

                checkedlistboxAvailableEquipment.SetItemChecked(i, settings.AvailableEquipment.Contains(equipment));
            }
        }

        private void lblPrimaryGoal_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblAge_TextChanged(object sender, EventArgs e)
        {                                      

        }

        private void settingsTableLayout_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboboxPrimaryGoal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboboxPrimaryGoal.SelectedItem is Goal value) 
                primaryGoal = value;
        }

        private void comboBoxSecondaryGoal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxSecondaryGoal.SelectedItem is Goal value)
                secondaryGoal = value;
        }

        private void comboboxExperiencelevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboboxExperiencelevel.SelectedItem is ExperienceLevel value)
                experienceLevel = value;
        }

        private void comboboxPreferredTrainingDays_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboboxPreferredTrainingDays.SelectedItem is int value)
                preferredTrainingDays = value;
        }

        private void comboboxPreferredTrainingIntensity_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboboxPreferredTrainingIntensity.SelectedItem is Frequency value)
                preferredTrainingIntensity = value;
        }

        private void comboboxPreferredWorkoutDifficulty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboboxPreferredWorkoutDifficulty.SelectedItem is Difficulty value)
                preferredWorkoutDifficulty = value;
        }

        private void comboboxCardioPreference_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboboxCardioPreference.SelectedItem is Frequency value)
                cardioPreference = value;
        }

        private void comboboxMainMuscleGroupPriority_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboboxMainMuscleGroupPriority.SelectedItem is MainMuscleGroup value)
                mainMuscleGroupPriority = value;
        }

        private void trackbarMotivationDisciplineInterpolation_ValueChanged(object sender, EventArgs e)
        {
            motivationDisciplineInterpolation = trackbarMotivationDisciplineInterpolation.Value/100.0;
        }

        private void trackbarCompoundIsolationInterpolation_ValueChanged(object sender, EventArgs e)
        {
            compoundIsolationInterpolation = trackbarCompoundIsolationInterpolation.Value / 100.0;
        }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtAge.Text, out int parsedAge))
            {
                age = parsedAge;
            }
            else
            {
                age = 0;
            }
        }

        private void txtPreferredSessionDuration_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtPreferredSessionDuration.Text, out int parsedDuration))
            {
                preferredSessionDuration = parsedDuration;
            }
            else
            {
                preferredSessionDuration = 0;
            }
        }
        private void checkedlistboxAvailableEquipment_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            Equipment equipment = (Equipment)checkedlistboxAvailableEquipment.Items[e.Index];

            if  (e.NewValue == CheckState.Checked)
            {
                availableEquipment.Append(equipment);
            }
            else
            {
                availableEquipment.Remove(equipment);
            }
        }

        private void btnDefault_Click(object sender, EventArgs e)
        {
            settings = new UserSettings();
            DisplaySettings();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CloseWindow();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            // dont want to modify user settings before confirming they are valid, so create new setting object
            settings = new UserSettings();

            settings.SimulatedDate = AcountManager.user.Settings.SimulatedDate;
            settings.ExerciseSelectionRegenerationCount = AcountManager.user.Settings.ExerciseSelectionRegenerationCount;
            settings.WorkoutTypeSelectionRegenerationCount = AcountManager.user.Settings.WorkoutTypeSelectionRegenerationCount;

            settings.PrimaryGoal = primaryGoal;
            settings.SecondaryGoal = secondaryGoal;
            settings.Age = age;
            settings.ExperienceLevel = experienceLevel;
            settings.PreferredSessionDuration = preferredSessionDuration;
            settings.PreferredTrainingDays = preferredTrainingDays;
            settings.MotivationDisciplineInterpolation = motivationDisciplineInterpolation;
            settings.PreferredTrainingIntensity = preferredTrainingIntensity;
            settings.CompoundIsolationInterpolation = compoundIsolationInterpolation;
            settings.PreferredWorkoutDifficulty = preferredWorkoutDifficulty;
            settings.CardioPreference = cardioPreference;
            settings.MainMuscleGroupPriority = mainMuscleGroupPriority;
            settings.AvailableEquipment = availableEquipment.ToArray();

            string validation = AcountManager.SettingsValidation(settings);

            if (validation == "Valid")
            {
                AcountManager.UpdateSettings(settings);
                CloseWindow();
            }
            else
            {
                lblError.Text = validation;
                lblError.Visible = true;
            }
        }

        private void CloseWindow()
        {
            Close();
        }
    }
}
