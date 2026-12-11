using NEA.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace NEA.Models.Entities
{
    // Change accessibility of certain parameters e.g. password
    public class User
    {
        // Properties of user class

        // References

        public UserSettings Settings { get; private set; }
        public WorkoutSchedule CurrentWorkoutSchedule { get; private set; }

        // Database-derived properties
        public string UserID { get; private set; }
        public string Email { get; private set; }
        public string Password { get; private set; }
        public DateTime DateCreated { get; private set; }

        // Constructor
        public User(string userID, string email, string password, DateTime dateCreated)
        {
            UserID = userID;
            Email = email;
            Password = password;
            DateCreated = dateCreated;
        }

        // Replace settings with new ones
        public void UpdateSettings(UserSettings newSettings)
        {
            Settings = newSettings;
        }

        // Give user object a reference to their settings
        public void UpdateWorkoutSchedule(WorkoutSchedule newWorkoutSchedule)
        {
            CurrentWorkoutSchedule = newWorkoutSchedule;
        }
    }
}
