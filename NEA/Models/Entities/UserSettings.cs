using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static NEA.Services.AcountManager;
using System.Threading.Tasks;

namespace NEA.Models.Entities
{
    public class UserSettings
    {    
        // Properties of user settiings class
        // All are from the UserSettings table
        public Goal PrimaryGoal { get; set; }
        public Goal SecondaryGoal { get; set; }
        public int Age { get; set; }
        public ExperienceLevel ExperienceLevel { get; set; }
        public int PreferredSessionDuration { get; set; }
        public int PreferredTrainingDays { get; set; }
        public double MotivationDisciplineInterpolation { get; set; }
        public Frequency PreferredTrainingIntensity { get; set; }
        public double CompoundIsolationInterpolation { get; set; }
        public Difficulty PreferredWorkoutDifficulty { get; set; }
        public Frequency CardioPreference { get; set; }
        public MainMuscleGroup MainMuscleGroupPriority { get; set; }
        public int ExerciseSelectionRegenerationCount { get; set; }
        public int WorkoutTypeSelectionRegenerationCount { get; set; }
        public DateTime SimulatedDate { get; set; }
        public Equipment[] AvailableEquipment { get; set; }

        // Constructor - sets settings to default settings
        public UserSettings()
        {
            AvailableEquipment = new Equipment[0];

            PrimaryGoal = primaryGoal_default;
            SecondaryGoal = secondaryGoal_default;
            Age = age_default;
            ExperienceLevel = experienceLevel_default;
            PreferredSessionDuration = preferredSessionDuration_default;
            PreferredTrainingDays = preferredTrainingDays_default;
            MotivationDisciplineInterpolation = motivationDisciplineInterpolation_default;
            PreferredTrainingIntensity = preferredTrainingIntensity_default;
            CompoundIsolationInterpolation = compoundIsolationInterpolation_default;
            PreferredWorkoutDifficulty = preferredWorkoutDifficulty_default;
            CardioPreference = cardioPreference_default;
            MainMuscleGroupPriority = mainMuscleGroupPriority_default;
            SimulatedDate = DateTime.Today;

            ResetRegenerationCounts();
        }

        // Performed when user's workout schedule is cleared
        public void ResetRegenerationCounts()
        {
            ExerciseSelectionRegenerationCount = 0;
            WorkoutTypeSelectionRegenerationCount = 0;
        }
    }
}
