using NEA.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static NEA.Services.ApplicationClock;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace NEA.Services
{
    public static class AcountManager
    {
        // Default settings to be used when acount has first been initialised

        public const Goal primaryGoal_default = Goal.MuscleGrowth;
        public const Goal secondaryGoal_default = Goal.Strength;
        public const int age_default = 25;
        public const ExperienceLevel experienceLevel_default = ExperienceLevel.Beginner;
        public const int preferredSessionDuration_default = 60;
        public const int preferredTrainingDays_default = 3;
        public const double motivationDisciplineInterpolation_default = 0.5f;
        public const Frequency preferredTrainingIntensity_default = Frequency.Moderate;
        public const double compoundIsolationInterpolation_default = 0.5f;
        public const Difficulty preferredWorkoutDifficulty_default = Difficulty.Moderate;
        public const Frequency cardioPreference_default = Frequency.Low;
        public const MainMuscleGroup mainMuscleGroupPriority_default = MainMuscleGroup.Chest;

        // Database reference
        private static DatabaseManager db;

        // Program works locally so it makes sense to store a single user
        public static User user;

        // Multiple methods require this so declared as global variable
        private static bool loggingInWithUsername;

        private static int MinUsernameLength = 3;
        private static int MaxUsernameLength = 20;
        private static int MinPasswordLength = 3;
        private static int MaxPasswordLength = 20;
        private static int MaxEmailLength = 255;

        // Update database reference
        public static void SendDatabase(DatabaseManager DB)
        {
            db = DB;
        }

        // Load up user's workout schedule page and settings - initialise necessary workout algorithms
        public static void InitialiseLogin (string usernameOrEmail, string password)
        {
            // Final check that login details are valid
            string email = loggingInWithUsername ? db.GetEmailFromUsername(usernameOrEmail) : usernameOrEmail;
            string username = !loggingInWithUsername ? db.GetUsernameFromEmail(usernameOrEmail) : usernameOrEmail;

            // Construct the user object
            user = new User(username, email, password, db.GetUserDateCreated(username));

            // Construct settings object - retrieve from UserSettings table
            UserSettings settings = db.GetUserSettings(username);

            // User's first time logging in
            if (settings == null)
            {
                // Constructor gives settings its default values
                settings = new UserSettings();

                db.InsertUserSettings(username, settings);
                settings = db.GetUserSettings(username);
            }

            // Give user a reference to their settings
            user.UpdateSettings(settings);

            ProgressAnalysis.AddaptSettingChanges(settings);

            // Give user a referece to their workout schedule
            user.UpdateWorkoutSchedule(db.GetWorkoutSchedule(user.UserID));
        }

        // Insert user acount record to database
        public static void CreateAcount(string username, string email, string password)
        {
            db.AddUser(username, email, password, DateTime.Today);
            db.InsertUserSettings(username, new UserSettings());
        }

        // Validation methods for acount creation / login form
        // If not valid all methods return the appropriate error message 

        public static string isValidLoginDetails (string usernameOrEmail, string password)
        {
            if (string.IsNullOrWhiteSpace(usernameOrEmail) || string.IsNullOrWhiteSpace(password))
            {
                return "Pleas ensure both fields are filled out";
            }
           bool valid = db.FindUsernameWithPassword(usernameOrEmail, password);
           loggingInWithUsername = valid;
           valid = !valid ? db.FindEmailWithPassword(usernameOrEmail, password) : valid;
           return valid ? "Valid" : "Invalid details. Please try again";
        }

        public static string UsernameInputValidation(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return "Please enter a username";
            }
            if (input.Length < MinUsernameLength || input.Length > MaxUsernameLength)
            {
                return string.Format("Username must be between {0}-{1} characters", MinUsernameLength, MaxUsernameLength);
            }
            // Also acounts for the rule "must not contain spaces"
            if (!Regex.IsMatch(input, @"^[a-zA-Z0-9_]+$"))
            {
                return "Username can only consist of letters, numbers, and underscores";
            }
            if (db.FindUser(input))
            {
                return "This username is already in use";
            }

            return "Valid";
        }

        public static string EmailInputValidation(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return "Please enter an email";
            }
            if (input.Length >= MaxEmailLength)
            {
                return string.Format("Email must be less than {0} characters", MaxEmailLength);
            }
            if (!Regex.IsMatch(input, @"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$"))
            {
                return "Must enter a valid email";
            }
            if (db.FindEmail(input))
            {
                return "This email address is already in use";
            }

            return "Valid";
        }

        public static string PasswordInputValidation(string input, string username, string email)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return "Please enter a password";
            }
            if (input.Length < MinPasswordLength || input.Length > MaxPasswordLength)
            {
                return string.Format("Password must be between {0}-{1} characters", MinPasswordLength, MaxPasswordLength);
            }
            if (input == username || input == email)
            {
                return "Password must not be identical to username or email";
            }
            return "Valid";
        }

        public static string PerformValidation(string username,  string email, string password)
        {
            string CurrentValidation = UsernameInputValidation(username);

            if (CurrentValidation != "Valid")
            {
                return CurrentValidation;
            }
            CurrentValidation = EmailInputValidation(email);
            if (CurrentValidation != "Valid")
            {
                return CurrentValidation;
            }
            CurrentValidation = PasswordInputValidation(password, username, email);
            if (CurrentValidation != "Valid")
            {
                return CurrentValidation;
            }
            return CurrentValidation;
        }

        public static string SettingsValidation(UserSettings settings)
        {
            if (settings.Age < 1 || settings.Age > 99)
            {
                return "Please enter an age between 1-99";
            }
            if (settings.PreferredSessionDuration < 15 || settings.PreferredSessionDuration > 120)
            {
                return "Preferred session durtion must be bwteeen 15-120 minutes";
            }
            return "Valid";
        }

        // Update the database
        private static void UpdateUserAvailableEquipment(Equipment [] newEquipments, Equipment[] currentEquipments)
        {
            // if current equipments dont contain a new equipment, equipment must be added
            foreach(var newEquipment in newEquipments.Except(currentEquipments))
            {
                Equipment match = Array.Find(currentEquipments, s => s > newEquipment);
                db.AddEquipmentForUser(newEquipment, user.UserID);
            }

            // if new equipments dont contain a current equipment, equipment must be removed
            foreach (var currentEquipment in currentEquipments.Except(newEquipments))
            {
                Equipment match = Array.Find(newEquipments, s => s > currentEquipment);
                db.RemoveEquipmentFromUser(currentEquipment, user.UserID);
            }
        }

        // Program-wide settings update - ensure all necessary classes and objects are notified of settings change
        public static void UpdateSettings(UserSettings settings)
        {
            UpdateUserAvailableEquipment(settings.AvailableEquipment, user.Settings.AvailableEquipment);
            db.UpdateUserSettings(user.UserID, settings);
            ProgressAnalysis.AddaptSettingChanges(settings);
            user.UpdateSettings(settings);
        }

        // Allow other classes to access the current workout schedule
        public static WorkoutSchedule GetWorkoutSchedule()
        {
            return user.CurrentWorkoutSchedule;
        }
    }
}