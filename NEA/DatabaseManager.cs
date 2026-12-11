using Microsoft.Data.Sqlite;
using NEA.Models.Entities;
using NEA.Models.LinkedLists;
using NEA.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace NEA
{

    public class DatabaseManager
    {

        // Define the file name and connection string
        private const string DbFileName = "nea_database.db";

        // Enables foreign key enforcement - e.g. prevents inserting workout belonging to a non-existent user
        private readonly string connectionString = $"Data Source={DbFileName};Foreign Keys=True";

        public void InitializeDatabase()
        {
            // Creates the database file automatically if it doesn't exist
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // Intitialises all of the tables for the database, defining their fields, primary keys, and foreign keys
                // Only initialises tables that don't already exist to prevent overwriting
                string CreateTables = @"
                 CREATE TABLE IF NOT EXISTS User (
                      UserID TEXT PRIMARY KEY UNIQUE,
                      Email TEXT NOT NULL UNIQUE,
                      PasswordHash TEXT NOT NULL,
                      DateCreated TEXT
                  );
                 
                CREATE TABLE IF NOT EXISTS UserSettings (
                    UserID TEXT NOT NULL PRIMARY KEY,
                    PrimaryGoal TEXT NOT NULL,
                    SecondaryGoal TEXT NOT NULL,
                    Age INTEGER NOT NULL CHECK (Age > 0),
                    ExperienceLevel TEXT NOT NULL,
                    PreferredSessionDuration INTEGER NOT NULL CHECK (PreferredSessionDuration > 0),
                    PreferredTrainingDays INTEGER NOT NULL CHECK (PreferredTrainingDays BETWEEN 1 AND 7),
                    MotivationDisciplineInterpolation REAL NOT NULL CHECK (MotivationDisciplineInterpolation BETWEEN 0 AND 1),
                    PreferredTrainingIntensity TEXT NOT NULL,
                    CompoundIsolationInterpolation REAL NOT NULL CHECK (CompoundIsolationInterpolation BETWEEN 0 AND 1),
                    PreferredWorkoutDifficulty TEXT NOT NULL,
                    CardioPreference TEXT NOT NULL,
                    MainMuscleGroupPriority TEXT NOT NULL,
                    SimulatedDate TEXT NOT NULL,
                    ExerciseSelectionRegenerationCount INTEGER NOT NULL DEFAULT 0 CHECK (ExerciseSelectionRegenerationCount >= 0),
                    WorkoutTypeSelectionRegenerationCount INTEGER NOT NULL DEFAULT 0 CHECK (WorkoutTypeSelectionRegenerationCount >= 0),
                    FOREIGN KEY (UserID) REFERENCES User(UserID)
                );
              
                 CREATE TABLE IF NOT EXISTS Exercise (
                      ExerciseID INTEGER PRIMARY KEY AUTOINCREMENT,
                      Name TEXT NOT NULL,
                      ExerciseType TEXT NOT NULL,
                      MovementPattern TEXT NOT NULL,
                      TargetMuscle TEXT NOT NULL,
                      Details TEXT NOT NULL,
                      TimeBased INTEGER NOT NULL DEFAULT 0
                        CHECK (TimeBased IN (0, 1)),
                      SpeedBased INTEGER NOT NULL DEFAULT 0
                        CHECK (SpeedBased IN (0, 1))
                        CHECK (SpeedBased = 0 OR TimeBased = 1)
                  );

                  CREATE TABLE IF NOT EXISTS UserAvailableEquipment (
                      UserAvailableEquipmentID INTEGER PRIMARY KEY AUTOINCREMENT,
                      Equipment TEXT NOT NULL,
                      UserID TEXT,
                      FOREIGN KEY (UserID) REFERENCES User(UserID)
                  );

                  CREATE TABLE IF NOT EXISTS ExerciseAvailableEquipment (
                      ExerciseAvailableEquipmentID INTEGER PRIMARY KEY AUTOINCREMENT,
                      Equipment TEXT NOT NULL,
                      ExerciseID INTEGER,
                      FOREIGN KEY (ExerciseID) REFERENCES Exercise(ExerciseID)
                  );
                   
                  CREATE TABLE IF NOT EXISTS Workout (
                      WorkoutID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                      UserID TEXT NOT NULL,
                      Date TEXT NOT NULL CHECK (length(Date) = 10 
                      AND Date GLOB '[0-9][0-9][0-9][0-9]-[0-1][0-9]-[0-3][0-9]'),
                      Completed INTEGER NOT NULL DEFAULT 0
                        CHECK (Completed IN (0, 1)),
                      WorkoutType TEXT NOT NULL,
                      FOREIGN KEY (UserID) REFERENCES User(UserID) 
                  );

                  CREATE TABLE IF NOT EXISTS WorkoutRepBasedSet (
                      WorkoutRepBasedSetID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                      WorkoutID INTEGER NOT NULL,
                      ExerciseID INTEGER NOT NULL,
                      TargetWeight REAL NOT NULL,
                      TargetReps INTEGER NOT NULL ,
                      RestDuration INTEGER NOT NULL,
                      CompletionStatus TEXT NOT NULL,
                      DifficultyIndex INTEGER NOT NULL CHECK (DifficultyIndex >= 0),
                      ConfigurationIndex INTEGER NOT NULL CHECK (ConfigurationIndex >= 0),
                      FOREIGN KEY (WorkoutID) REFERENCES Workout(WorkoutID), 
                      FOREIGN KEY (ExerciseID) REFERENCES Exercise(ExerciseID)
                  );

                  CREATE TABLE IF NOT EXISTS WorkoutTimedExercise (
                      WorkoutTimedExerciseID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                      WorkoutID INTEGER NOT NULL,
                      ExerciseID INTEGER NOT NULL ,
                      TargetSpeed REAL NOT NULL,
                      Duration INTEGER NOT NULL ,
                      RestDuration INTEGER NOT NULL,
                      CompletionStatus TEXT NOT NULL,
                      DifficultyIndex INTEGER NOT NULL CHECK (DifficultyIndex >= 0),
                      ConfigurationIndex INTEGER NOT NULL CHECK (ConfigurationIndex >= 0),
                      FOREIGN KEY (WorkoutID) REFERENCES Workout(WorkoutID), 
                      FOREIGN KEY (ExerciseID) REFERENCES Exercise(ExerciseID) 
                  );
                

                  CREATE TABLE IF NOT EXISTS UserRepBasedSetTargets (
                      UserRepBasedSetTargetsID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                      UserID TEXT NOT NULL,
                      ExerciseID INTEGER NOT NULL,
                      Reps INTEGER NOT NULL CHECK (Reps > 0),
                      Weight REAL NOT NULL CHECK (Weight >= 0),
                      RestDuration INT NOT NULL CHECK (RestDuration > 0),
                      DifficultyIndex INTEGER NOT NULL DEFAULT 0,
                      ConfigurationIndex INTEGER NOT NULL DEFAULT 0,
                      FOREIGN KEY (UserID) REFERENCES User(UserID), 
                      FOREIGN KEY (ExerciseID) REFERENCES Exercise(ExerciseID) 
                  );

                  CREATE TABLE IF NOT EXISTS UserTimedTargets (
                      UserTimedTargetsID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                      UserID TEXT NOT NULL,
                      ExerciseID INTEGER NOT NULL,
                      Duration INTEGER NOT NULL CHECK (Duration > 0),
                      Speed REAL NOT NULL DEFAULT 0 CHECK (Speed >= 0),
                      RestDuration INT CHECK (RestDuration > 0),
                      DifficultyIndex INTEGER NOT NULL DEFAULT 0,
                      ConfigurationIndex INTEGER NOT NULL DEFAULT 0,
                      FOREIGN KEY (UserID) REFERENCES User(UserID), 
                      FOREIGN KEY (ExerciseID) REFERENCES Exercise(ExerciseID) 
                  );";

                // performs the SQL Query
                using (var command = new SqliteCommand(CreateTables, connection))
                {
                    command.ExecuteNonQuery();
                }

                // Instructs SQLite to enforce foreign key constraints.
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "PRAGMA foreign_keys = ON;";
                    command.ExecuteNonQuery();
                }
            }
        }

        //UTILITY FUNCTIONS

        // 2 functions converts between DateTime objects and the SQLite date format (yyyy-MM-dd), so dates can be compared and ordered chronologically in SQL queries

        private DateTime StringToDate(object String)
        {  
            return DateTime.ParseExact(String.ToString(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        }

        private string DateToString(DateTime Date)
        {
            return Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        // GENERALISED DATABASE FUNCTIONS

        //Retrieves from a specified table an element of data within a specificed field for a specific record
        //Generic type parameter improves reusability as it means method works for any data types
        private T GetFieldFromKey<T>(string table, string pkFieldName, string pk, string field)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = $@"
                    SELECT {field}
                    FROM {table}
                    WHERE {pkFieldName} = @pk;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@pk", pk);

                    object result = command.ExecuteScalar();

                    if (result != null & result != DBNull.Value)
                    {
                        return (T)Convert.ChangeType(result, typeof(T));
                    }

                    // Returns the default value of T if no matching value is found
                    return default(T);
                }
            }
        }

        //Retrieves from a specified table a value in a record with 2 specific attributes
        private string GetKeyFromTwoFields(string table, string pkFieldName, string field1Name,string field1, string field2Name, string field2)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = $@"
                    SELECT {pkFieldName}
                    FROM {table}
                    WHERE {field1Name} = @field1
                      AND {field2Name} = @field2
                    LIMIT 1;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@field1", field1);
                    command.Parameters.AddWithValue("@field2", field2);

                    object result = command.ExecuteScalar();

                    // Ensures null is returned if record if value is not found
                    return result == null || result == DBNull.Value ? null: result.ToString();
                }
            }
        }

        //Retrieves from a table an array of elements of data within a specified field for all records with a specific attribute
        private string[] GetMultiValuesInFieldFromKey(string table, string pkFieldName, string keyAttribute, string field)
        {
            CustomLinkedList<string> cells =new CustomLinkedList<string>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = $@"
                    SELECT {field}
                    FROM {table}
                    WHERE {pkFieldName} = @pk;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@pk", keyAttribute);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cells.Append(reader[field].ToString());
                        }
                    }
                }
            }

            return cells.ToArray();
        }

        //Retrieves from a table an array of elements of data within a specified field for all records with specific 2 attributes
        private string[] GetMultiValuesInFieldFrom2Keys(string table, string pkFieldName1, string keyAttribute1, string pkFieldName2, string keyAttribute2, string field)
        {
            CustomLinkedList<string> cells = new CustomLinkedList<string>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // Currently, function is only ever used for UserRepBasedSetTarget table so it is order ascendingly by UserRepBasedSetTargetsID
                // Ensures, as of this current stage, set retrieval is robust and sets dont get mismatched to different exercises
                string sql = $@"
                    SELECT {field}
                    FROM {table}
                    WHERE {pkFieldName1} = @p1k
                    AND {pkFieldName2} = @pk2
                    ORDER BY UserRepBasedSetTargetsID ASC;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@p1k", keyAttribute1);
                    command.Parameters.AddWithValue("@pk2", keyAttribute2);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cells.Append(reader[field].ToString());
                        }
                    }
                }
            }

            return cells.ToArray();
        }

        // Checks if a record exists within table with a specific attribute
        public bool RecordExistsFromOneField(string tableName, string fieldName, string fieldValue) 
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = $@"
                    SELECT 1
                    FROM {tableName}
                    WHERE {fieldName} = @FieldValue
                    LIMIT 1;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@FieldValue", fieldValue);

                    // returns true if record  found
                    return command.ExecuteScalar() != null;
                }
            }
        }

        // Checks if a record exists within table with 2 specific attributes
        public bool RecordExistsFrom2Fields(string tableName, string fieldName1, string fieldValue1, string fieldName2, string fieldValue2)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = $@"
                    SELECT 1
                    FROM {tableName}
                    WHERE {fieldName1} = @FieldValue1
                    AND {fieldName2} = @FieldValue2
                    LIMIT 1;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@FieldValue1", fieldValue1);
                    command.Parameters.AddWithValue("@FieldValue2", fieldValue2);

                    // returns true if record  found
                    return command.ExecuteScalar() != null;
                }
            }
        }

        // USER METHODS

        // Adds a record to User table
        public void AddUser(string UserID, string email, string PasswordHash, DateTime DateCreated)
        {
            string sqlDateText = DateToString(DateCreated);
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"

                INSERT INTO User
                (UserID, Email, PasswordHash, DateCreated)
                VALUES
                 (@UserID, @Email, @PasswordHash, @DateCreated);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@PasswordHash", PasswordHash);
                    command.Parameters.AddWithValue("@DateCreated", sqlDateText);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Checks if username is found in the User table
        public bool FindUser(string username)
        {
            return RecordExistsFromOneField("User", "UserID", username);
        }

        // Checks if email is found in the User table
        public bool FindEmail(string email)
        {
            return RecordExistsFromOneField("User", "Email", email);
        }

        // Checks if email is found in a record in User table with same password
        public bool FindEmailWithPassword(string email, string password)
        {
            return RecordExistsFrom2Fields("User", "Email", email, "PasswordHash", password);
        }


        // Checks if username is found in a record in User table with same password
        public bool FindUsernameWithPassword(string username, string password)
        {
            return RecordExistsFrom2Fields("User", "UserID", username, "PasswordHash", password);
        }


        // Returns the date a user created their acount from User table
        public DateTime GetUserDateCreated(string username)
        {
            return StringToDate(GetFieldFromKey<string>("User", "UserID", username, "DateCreated"));
        }

        // Retrieves the username associated with a specific email
        public string GetUsernameFromEmail(string email)
        {
            return GetFieldFromKey<string>("User", "Email", email, "UserID");
        }

        // Retrieves the email associated with a specific username
        public string GetEmailFromUsername(string username)
        {
            return GetFieldFromKey<string>("User", "UserID", username, "Email");
        }

        // USER-SETTINGS METHODS:

        // Adds a record to UserSettings table - associates a selection of settings with a specific user
        public void InsertUserSettings(string UserID, UserSettings settings)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                INSERT INTO UserSettings
                (UserID, PrimaryGoal, SecondaryGoal, Age, ExperienceLevel, PreferredSessionDuration, PreferredTrainingDays,
                MotivationDisciplineInterpolation, PreferredTrainingIntensity, CompoundIsolationInterpolation, PreferredWorkoutDifficulty,
                CardioPreference, MainMuscleGroupPriority, ExerciseSelectionRegenerationCount, WorkoutTypeSelectionRegenerationCount, SimulatedDate)
                VALUES
                (@UserID, @PrimaryGoal, @SecondaryGoal, @Age, @ExperienceLevel, @PreferredSessionDuration, @PreferredTrainingDays,
                @MotivationDisciplineInterpolation, @PreferredTrainingIntensity,@CompoundIsolationInterpolation, @PreferredWorkoutDifficulty,
                @CardioPreference, @MainMuscleGroupPriority,  @ExerciseSelectionRegenerationCount, @WorkoutTypeSelectionRegenerationCount, @SimulatedDate);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@PrimaryGoal", settings.PrimaryGoal.ToString());
                    command.Parameters.AddWithValue("@SecondaryGoal", settings.SecondaryGoal.ToString());
                    command.Parameters.AddWithValue("@Age", settings.Age);
                    command.Parameters.AddWithValue("@ExperienceLevel", settings.ExperienceLevel.ToString());
                    command.Parameters.AddWithValue("@PreferredSessionDuration", settings.PreferredSessionDuration);
                    command.Parameters.AddWithValue("@PreferredTrainingDays", settings.PreferredTrainingDays);
                    command.Parameters.AddWithValue("@MotivationDisciplineInterpolation", settings.MotivationDisciplineInterpolation);
                    command.Parameters.AddWithValue("@PreferredTrainingIntensity", settings.PreferredTrainingIntensity.ToString());
                    command.Parameters.AddWithValue("@CompoundIsolationInterpolation", settings.CompoundIsolationInterpolation);
                    command.Parameters.AddWithValue("@PreferredWorkoutDifficulty", settings.PreferredWorkoutDifficulty.ToString());
                    command.Parameters.AddWithValue("@CardioPreference", settings.CardioPreference.ToString());
                    command.Parameters.AddWithValue("@MainMuscleGroupPriority", settings.MainMuscleGroupPriority.ToString());
                    command.Parameters.AddWithValue("@ExerciseSelectionRegenerationCount", settings.ExerciseSelectionRegenerationCount);
                    command.Parameters.AddWithValue("@WorkoutTypeSelectionRegenerationCount", settings.WorkoutTypeSelectionRegenerationCount);
                    command.Parameters.AddWithValue("@SimulatedDate", DateToString(settings.SimulatedDate));

                    command.ExecuteNonQuery();
                }
            }
        }

        // Updates settings for a specific user
        public void UpdateUserSettings(string userID, UserSettings settings)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                UPDATE UserSettings
                SET PrimaryGoal = @PrimaryGoal,
                    SecondaryGoal = @SecondaryGoal,
                    Age = @Age,
                    ExperienceLevel = @ExperienceLevel,
                    PreferredSessionDuration = @PreferredSessionDuration,
                    PreferredTrainingDays = @PreferredTrainingDays,
                    MotivationDisciplineInterpolation = @MotivationDisciplineInterpolation,
                    PreferredTrainingIntensity = @PreferredTrainingIntensity,
                    CompoundIsolationInterpolation = @CompoundIsolationInterpolation,
                    PreferredWorkoutDifficulty = @PreferredWorkoutDifficulty,
                    CardioPreference = @CardioPreference,
                    MainMuscleGroupPriority = @MainMuscleGroupPriority
                WHERE UserID = @UserID;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.Parameters.AddWithValue("@PrimaryGoal", settings.PrimaryGoal.ToString());
                    command.Parameters.AddWithValue("@SecondaryGoal", settings.SecondaryGoal.ToString());
                    command.Parameters.AddWithValue("@Age", settings.Age);
                    command.Parameters.AddWithValue("@ExperienceLevel", settings.ExperienceLevel.ToString());
                    command.Parameters.AddWithValue("@PreferredSessionDuration", settings.PreferredSessionDuration);
                    command.Parameters.AddWithValue("@PreferredTrainingDays", settings.PreferredTrainingDays);
                    command.Parameters.AddWithValue("@MotivationDisciplineInterpolation", settings.MotivationDisciplineInterpolation);
                    command.Parameters.AddWithValue("@PreferredTrainingIntensity", settings.PreferredTrainingIntensity.ToString());
                    command.Parameters.AddWithValue("@CompoundIsolationInterpolation", settings.CompoundIsolationInterpolation);
                    command.Parameters.AddWithValue("@PreferredWorkoutDifficulty", settings.PreferredWorkoutDifficulty.ToString());
                    command.Parameters.AddWithValue("@CardioPreference", settings.CardioPreference.ToString());
                    command.Parameters.AddWithValue("@MainMuscleGroupPriority", settings.MainMuscleGroupPriority.ToString());

                    command.ExecuteNonQuery();
                }
            }
        }

        // Retrieve settings from user
        public UserSettings GetUserSettings(string UserID)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                SELECT *
                FROM UserSettings
                WHERE UserID = @UserID
                LIMIT 1;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);

                    using (var reader = command.ExecuteReader())
                    {
                        // Returns null if user record is not found
                        if (!reader.Read())
                        {
                            return null;
                        }

                        // Returns retrieved settings as UserSettings object
                        return new UserSettings
                        {
                            PrimaryGoal = (Goal)Enum.Parse(typeof(Goal), reader["PrimaryGoal"].ToString()),
                            SecondaryGoal = (Goal)Enum.Parse(typeof(Goal), reader["SecondaryGoal"].ToString()),
                            Age = Convert.ToInt32(reader["Age"]),
                            ExperienceLevel = (ExperienceLevel)Enum.Parse(typeof(ExperienceLevel), reader["ExperienceLevel"].ToString()),
                            PreferredSessionDuration = Convert.ToInt32(reader["PreferredSessionDuration"]),
                            PreferredTrainingDays = Convert.ToInt32(reader["PreferredTrainingDays"]),
                            MotivationDisciplineInterpolation = Convert.ToDouble(reader["MotivationDisciplineInterpolation"]),
                            PreferredTrainingIntensity = (Frequency)Enum.Parse(typeof(Frequency), reader["PreferredTrainingIntensity"].ToString()),
                            CompoundIsolationInterpolation = Convert.ToDouble(reader["CompoundIsolationInterpolation"]),
                            PreferredWorkoutDifficulty = (Difficulty)Enum.Parse(typeof(Difficulty), reader["PreferredWorkoutDifficulty"].ToString()),
                            CardioPreference = (Frequency)Enum.Parse(typeof(Frequency), reader["CardioPreference"].ToString()),
                            MainMuscleGroupPriority = (MainMuscleGroup)Enum.Parse(typeof(MainMuscleGroup), reader["MainMuscleGroupPriority"].ToString()),
                            ExerciseSelectionRegenerationCount = Convert.ToInt32(reader["ExerciseSelectionRegenerationCount"]),
                            WorkoutTypeSelectionRegenerationCount = Convert.ToInt32(reader["WorkoutTypeSelectionRegenerationCount"]),
                            AvailableEquipment = GetUserAvailableEquipment(UserID),
                            SimulatedDate = StringToDate(reader["SimulatedDate"].ToString()).Date
                        };
                    }
                }
            }
        }

        // Updates regeneration indexes independantly from other settings, allowing regeneration data to be saved without overwriting current settings
        public void UpdateRegenerationIndexes(string userID, int ExerciseSelectionRegenerationCount, int WorkoutTypeSelectionRegenerationCount)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                UPDATE UserSettings
                SET ExerciseSelectionRegenerationCount = @ExerciseSelectionRegenerationCount,
                    WorkoutTypeSelectionRegenerationCount = @WorkoutTypeSelectionRegenerationCount
                WHERE UserID = @UserID;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ExerciseSelectionRegenerationCount", ExerciseSelectionRegenerationCount);
                    command.Parameters.AddWithValue("@WorkoutTypeSelectionRegenerationCount", WorkoutTypeSelectionRegenerationCount);
                    command.Parameters.AddWithValue("@UserID", userID);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Updates the current virtual date stored for the user
        public void UpdateSimulatedDate(string UserID, DateTime date)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                UPDATE UserSettings
                SET SimulatedDate = @SimulatedDate
                WHERE UserID = @UserID;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@SimulatedDate", DateToString(date.Date));

                    command.ExecuteNonQuery();
                }
            }
        }

        // EXERCISE METHODS


        //Functions for retrieving a field of data from the ExerciseTable
        public int GetExerciseID(string exerciseName)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                     SELECT ExerciseID
                     FROM Exercise
                     WHERE Name = @Name;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Name", exerciseName);

                    object result = command.ExecuteScalar();

                    if (result != null)
                    {
                        return Convert.ToInt32(result);
                    }

                    return -1;
                }
            }
        }

        // Adds an exercise to Exercise table
        public void AddExerciseRecord(string name, ExerciseType exerciseType, MovementPattern movementPattern, MuscleGroup targetMuscle,
            string details, bool timeBased, bool speedBased)
        {
            int timeBasedInt = timeBased ? 1 : 0;
            int speedBasedInt = speedBased ? 1 : 0;

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                INSERT INTO Exercise
                (Name, ExerciseType, MovementPattern, TargetMuscle, Details, Timebased, SpeedBased)
                VALUES
                (@Name, @ExerciseType, @MovementPattern, @TargetMuscle, @Details, @Timebased, @SpeedBased);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@ExerciseType", exerciseType.ToString());
                    command.Parameters.AddWithValue("@TargetMuscle", targetMuscle.ToString());
                    command.Parameters.AddWithValue("@Details", details);
                    command.Parameters.AddWithValue("@MovementPattern", movementPattern.ToString());
                    command.Parameters.AddWithValue("@Timebased", timeBasedInt);
                    command.Parameters.AddWithValue("@SpeedBased", speedBasedInt);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Retrieves exercise name in record identified by ExerciseID
        public string GetExerciseName(int ExerciseID)
        {
            return GetFieldFromKey<string>("Exercise", "ExerciseID", ExerciseID.ToString(), "Name");
        }

        // Retrieves exercise type in record identified by ExerciseID
        public ExerciseType GetExerciseType(int ExerciseID)
        {
            return (ExerciseType)Enum.Parse(typeof(ExerciseType), GetFieldFromKey<string>("Exercise", "ExerciseID", ExerciseID.ToString(), "ExerciseType"));
        }

        // Retrieves movement pattern in record identified by ExerciseID
        public MovementPattern GetExerciseMovementPattern(int ExerciseID)
        {
            return (MovementPattern)Enum.Parse(typeof(MovementPattern), GetFieldFromKey<string>("Exercise", "ExerciseID", ExerciseID.ToString(), "MovementPattern"));
        }

        // Retrieves primary muscle group in record identified by ExerciseID
        public MuscleGroup GetExerciseTargetMuscle(int ExerciseID)
        {
            return (MuscleGroup)Enum.Parse(typeof(MuscleGroup), GetFieldFromKey<string>("Exercise", "ExerciseID", ExerciseID.ToString(), "TargetMuscle"));
        }

        // Retrieves exercise details in record identified by ExerciseID
        public string GetExerciseDetails(int ExerciseID)
        {
            return GetFieldFromKey<string>("Exercise", "ExerciseID", ExerciseID.ToString(), "Details");
        }

        // Retrieves the entire exercise catalogue
        public Exercise[] GetExerciseLibrary()
        {
            CustomLinkedList<Exercise> exercises = new CustomLinkedList<Exercise>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // SQL query retrieves all exercise records
                string sql = @"
                SELECT *
                FROM Exercise";

                using (var command = new SqliteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {  
                        //converting SQl data to exercise object type

                        int exerciseID = Convert.ToInt32(reader["ExerciseID"]);
                        string name = reader["Name"].ToString();
                        string details = reader["Details"].ToString();
                        ExerciseType exerciseType = (ExerciseType)Enum.Parse(typeof(ExerciseType), reader["ExerciseType"].ToString());
                        MovementPattern movementPattern = (MovementPattern)Enum.Parse(typeof(MovementPattern), reader["MovementPattern"].ToString());
                        MuscleGroup targetMuscle = (MuscleGroup)Enum.Parse(typeof(MuscleGroup), reader["TargetMuscle"].ToString());
                  
                        // converting SQL integer-based bool to standard c# bool
                        bool timeBased = Convert.ToInt32(reader["TimeBased"]) == 1;

                        Exercise exercise;

                        //seperate exercise into Timed or RepBased exercise
                        if (timeBased)
                        {
                            bool speedBased = Convert.ToInt32(reader["SpeedBased"]) == 1;
                            exercise = new TimedExercise(name, details, exerciseType, movementPattern, targetMuscle, 0, speedBased ? 1 : 0, 0);
                        }
                        else
                        {
                            exercise = new RepBasedExercise(name,details,exerciseType,movementPattern, targetMuscle, 0, new Set[0]);
                        }

                        //ensure exercise has required properties
                        exercise.ExerciseID = exerciseID;
                        exercise.UpdateDB(this);
                        exercise.SetSecondaryMuscleGroupContributions();

                        exercises.Append(exercise);
                    }
                }
            }

            return exercises.ToArray();
        }


        // USER-AVAILABLE-EQUIPMENT METHODS

        // Associates a piece of equipment with a user
        public void AddEquipmentForUser(Equipment Equipment, string UserID)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                INSERT INTO UserAvailableEquipment
                (Equipment, UserID)
                VALUES
                (@Equipment, @UserID);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Equipment", Equipment.ToString());
                    command.Parameters.AddWithValue("@UserID", UserID);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Disassociates a piece of equipment from user
        public void RemoveEquipmentFromUser(Equipment Equipment, string UserID)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                DELETE FROM UserAvailableEquipment
                WHERE UserID = @UserID AND Equipment = @Equipment";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@Equipment", Equipment.ToString());

                    command.ExecuteNonQuery();
                }
            }
        }


        // Returns a list of all the available equipment the user has
        public Equipment[] GetUserAvailableEquipment(string userID)
        {
            // Performs conversion from SQL string to enum Equipment member
            return Array.ConvertAll(
                GetMultiValuesInFieldFromKey("UserAvailableEquipment", "UserID", userID, "Equipment"),
                value => (Equipment)Enum.Parse(typeof(Equipment), value)
            );
        }

        // EXERCISE-AVAILABLE-EQUIPMENT METHODS

        //Makes program declare that an exercise requires a piece of equipment
        public void AddEquipmentForExercise(Equipment Equipment, int ExerciseID)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                INSERT INTO ExerciseAvailableEquipment
                (Equipment, ExerciseID)
                VALUES
                (@Equipment, @ExerciseID);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Equipment", Equipment.ToString());
                    command.Parameters.AddWithValue("@ExerciseID", ExerciseID);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Returns an array of all the equipment for which an exercise supports 
        public Equipment[] GetExerciseAvailableEquipment(int exerciseID)
        {
            // Performs conversion from SQL string to enum Equipment member
            return Array.ConvertAll(
                GetMultiValuesInFieldFromKey("ExerciseAvailableEquipment", "ExerciseID", exerciseID.ToString(), "Equipment"),
                value => (Equipment)Enum.Parse(typeof(Equipment), value)
            );
        }


        // USER-REP-BASED-TARGETS METHODS

        // Adds to UserRepBasedSetTargets table the properties of an individual set which the user should perform for a rep-based exercise
        public void AddUserSetTarget(string UserID, int ExerciseID, int Reps, double Weight, double RestDuration, int DifficultyIndex, int ConfigurationIndex)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                INSERT INTO UserRepBasedSetTargets
                (UserID, ExerciseID, Reps, Weight, RestDuration, DifficultyIndex, ConfigurationIndex)
                VALUES
                (@UserID, @ExerciseID, @Reps, @Weight, @RestDuration, @DifficultyIndex, @ConfigurationIndex);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@ExerciseID", ExerciseID);
                    command.Parameters.AddWithValue("@Reps", Reps);
                    command.Parameters.AddWithValue("@Weight", Weight);
                    command.Parameters.AddWithValue("@RestDuration", RestDuration);
                    command.Parameters.AddWithValue("@DifficultyIndex", DifficultyIndex);
                    command.Parameters.AddWithValue("@ConfigurationIndex", ConfigurationIndex);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Removes from UserRepBasedSetTargets table the properties of an individual set for a rep-based exercise, so new targets can be applied and inserted
        // Using an UPDATE statement would be too complicated as number of sets for an exercise can change when Progress Analysis algorithm runs
        public void RemoveUserSetTargets(string UserID, int ExerciseID)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                DELETE FROM UserRepBasedSetTargets WHERE UserID = @UserID AND ExerciseID = @ExerciseID";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@ExerciseID", ExerciseID);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Retrieves the user's current targets for a rep-based exericse, returning each individual set
        public Set[] GetTargetsForUserSets(string UserID, int ExerciseID)
        {
            // retrieving properties for each set

            int[] repetitions = Array.ConvertAll(GetMultiValuesInFieldFrom2Keys("UserRepBasedSetTargets", "ExerciseID", ExerciseID.ToString(), "UserID", UserID, "Reps"), int.Parse);

            if (repetitions.Length == 0)
                return null;

            double[] weight = Array.ConvertAll(GetMultiValuesInFieldFrom2Keys("UserRepBasedSetTargets", "ExerciseID", ExerciseID.ToString(), "UserID", UserID, "Weight"), double.Parse);
            double[] restDurations = Array.ConvertAll(GetMultiValuesInFieldFrom2Keys("UserRepBasedSetTargets", "ExerciseID", ExerciseID.ToString(), "UserID", UserID, "RestDuration"), double.Parse);
          
            // each set has repetitions, so the total sets would be equal to number of records with repetition values belonging to same UserID and ExerciseID
            Set[] Sets = new Set[repetitions.Length];

            //converting SQL data to Set object type
            for (int i = 0; i < repetitions.Length; i++)
            {
                Set set = new Set(weight[i], repetitions[i], restDurations[i]);
                Sets[i] = set;
            }

            return Sets;
        }

        // Retrieves the difficulty index for the Progress Analysis algorithm to use for a user's rep-based exercise
        public int GetRepBasedDifficultyIndex(string UserID, int ExerciseID)
        {
            string result = GetKeyFromTwoFields("UserRepBasedSetTargets", "DifficultyIndex", "UserID", UserID, "ExerciseID", ExerciseID.ToString() );

            return result == null ? 0 : Convert.ToInt32(result);
        }

        // Retrieves the configuration index for the Progress Analysis algorithm to use for a user's rep-based exercise
        public int GetRepBasedConfigurationIndex(string UserID, int ExerciseID)
        {
            string result = GetKeyFromTwoFields("UserRepBasedSetTargets", "ConfigurationIndex", "UserID", UserID, "ExerciseID", ExerciseID.ToString());

            return result == null ? 0 : Convert.ToInt32(result);
        }


        // USER-TIMED-TARGETS METHODS

        // Adds to UserTimedTargets table the properties of a timed exercise which the user should perform
        public void AddUserTimedTarget(string UserID, int ExerciseID, int Duration, double Speed, int restDuration)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                INSERT INTO UserTimedTargets
                (UserID, ExerciseID, Duration, Speed, RestDuration)
                VALUES
                (@UserID, @ExerciseID, @Duration, @Speed, @RestDuration);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@ExerciseID", ExerciseID);
                    command.Parameters.AddWithValue("@Duration", Duration);
                    command.Parameters.AddWithValue("@Speed", Speed);
                    command.Parameters.AddWithValue("@RestDuration", restDuration);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Updates the UserTimedTargets table with new properties of a timed exercise which the user should perform
        public void UpdateUserTimedTarget(string UserID, int ExerciseID, int Duration, double Speed, double RestDuration, int DifficultyIndex, int ConfigurationIndex)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                UPDATE UserTimedTargets
                SET Duration = @Duration,
                    Speed = @Speed,
                    RestDuration = @RestDuration,
                    DifficultyIndex = @DifficultyIndex,
                    ConfigurationIndex = @ConfigurationIndex
                WHERE UserID = @UserID AND ExerciseID = @ExerciseID";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@ExerciseID", ExerciseID);
                    command.Parameters.AddWithValue("@Duration", Duration);
                    command.Parameters.AddWithValue("@Speed", Speed);
                    command.Parameters.AddWithValue("@RestDuration", RestDuration);
                    command.Parameters.AddWithValue("@DifficultyIndex", DifficultyIndex);
                    command.Parameters.AddWithValue("@ConfigurationIndex", ConfigurationIndex);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Retrieves the user's current targets for a timed exercise
        public TimedExercise GetTargetsForUserTimedExercise(string UserID, int ExerciseID)
        {
            string PK = GetKeyFromTwoFields("UserTimedTargets", "UserTimedTargetsID", "UserID", UserID, "ExerciseID", ExerciseID.ToString());
          
            if (PK == null)
            {
                return null;
            }

            double speed = GetFieldFromKey<double>("UserTimedTargets", "UserTimedTargetsID", PK, "Speed");
            int duration = GetFieldFromKey<int>("UserTimedTargets", "UserTimedTargetsID", PK, "Duration");
            int RestDuration = GetFieldFromKey<int>("UserTimedTargets", "UserTimedTargetsID", PK, "RestDuration");

            string exerciseName = GetExerciseName(ExerciseID);
            string exerciseDescription = GetExerciseDetails(ExerciseID);
            MuscleGroup exerciseTargetMuscle = GetExerciseTargetMuscle(ExerciseID);
            MovementPattern movementPattern = GetExerciseMovementPattern(ExerciseID);
            ExerciseType exerciseType = GetExerciseType(ExerciseID);

            TimedExercise timedExercise = new TimedExercise(exerciseName, exerciseDescription, exerciseType, movementPattern, exerciseTargetMuscle,
                RestDuration, speed, duration);

            timedExercise.ExerciseID = ExerciseID;
            timedExercise.UpdateDB(this);
            timedExercise.SetSecondaryMuscleGroupContributions();

            return timedExercise;
        }

        // Retrieves the difficulty index for the Progress Analysis algorithm to use for a user's timed exercise
        public int GetTimedDifficultyIndex(string UserID, int ExerciseID)
        {
            string result = GetKeyFromTwoFields("UserTimedTargets", "DifficultyIndex", "UserID", UserID, "ExerciseID", ExerciseID.ToString());

            return result == null ? 0 : Convert.ToInt32(result);
        }

        // Retrieves the configuration index for the Progress Analysis algorithm to use for a user's timed exercise
        public int GetTimedConfigurationIndex(string UserID, int ExerciseID)
        {
            string result = GetKeyFromTwoFields("UserTimedTargets", "ConfigurationIndex", "UserID", UserID, "ExerciseID", ExerciseID.ToString());

            return result == null ? 0 : Convert.ToInt32(result);
        }

        // WORKOUT METHODS

        // Inserts a record into the Workout table
        public int AddWorkout(string UserID, DateTime Date, WorkoutType workoutType)
        {
            string sqlDateText = DateToString(Date);

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                INSERT INTO Workout
                (UserID, Date, Completed, WorkoutType)
                VALUES 
                (@UserID, @Date, 0, @workoutType)
                RETURNING WorkoutID;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@Date", sqlDateText);
                    command.Parameters.AddWithValue("@workoutType", workoutType);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // Removes a record from the Workout table
        // Also removes associated rep-based and timed exercises with the workout
        public void RemoveWorkout(int WorkoutID)
        {
            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    string query = @"                      
                    DELETE FROM WorkoutRepBasedSet WHERE WorkoutID = @WorkoutID;

                    DELETE FROM WorkoutTimedExercise WHERE WorkoutID = @WorkoutID;
                
                    DELETE FROM Workout WHERE WorkoutID = @WorkoutID;
                    ";

                    using (SqliteCommand command = new SqliteCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@WorkoutID", WorkoutID);
                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
        }

        // Updates the completed parameter for a workout
        public void UpdateWorkoutCompletion(int WorkoutID, bool Completed)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                UPDATE Workout           
                SET Completed = @Completed
                WHERE WorkoutID = @WorkoutID;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@WorkoutID", WorkoutID);
                    command.Parameters.AddWithValue("@Completed", Completed ? 1 : 0);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Retrieves the user's past workout history, and workouts which have not occured but are apart of the user's current workout schedule
        // Filters retrieved workout selection between 2 dates
        public Workout[] GetWorkoutsForUser(string UserID, DateTime startDate, DateTime endDate)
        {
            CustomLinkedList<Workout> workouts = new CustomLinkedList<Workout>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // ensure selection is between 2 dates, and is ordered ascendingly by date
                string sql = @"
                SELECT *
                FROM Workout
                WHERE UserID = @UserID
                AND Date >= @StartDate
                AND Date <= @EndDate
                ORDER BY Date ASC;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@StartDate", DateToString(startDate.Date));
                    command.Parameters.AddWithValue("@EndDate", DateToString(endDate.Date));

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Converts SQL data to Workout object type

                            int workoutID = Convert.ToInt32(reader["WorkoutID"]);
                            DateTime date = StringToDate(reader["Date"].ToString()).Date;
                            WorkoutType workoutType = (WorkoutType)Enum.Parse(typeof(WorkoutType), reader["WorkoutType"].ToString());
                            bool completed = Convert.ToInt32(reader["Completed"]) == 1;

                            //Retrieve exercises part of workout

                            Exercise[] exercises = GetExercisesForWorkout(workoutID);

                            Workout workout = new Workout(workoutID, workoutType, date, exercises, this, completed);

                            workouts.Append(workout);
                        }
                    }
                }
            }

            return workouts.ToArray();
        }

        // Retrieves list of workouts which are part of current week, meaning they are part of the current workout schedule. This then forms a workout schedule
        public WorkoutSchedule GetWorkoutSchedule(string UserID)
        {
            // Retrieving dates which define the time range of the current worout schedule
            DateTime startDate = ApplicationClock.GetDateFromDayOfWeek(DayOfWeek.Monday).Date;
            DateTime endDate = ApplicationClock.GetDateFromDayOfWeek(DayOfWeek.Sunday).Date;

            Workout[] workouts = GetWorkoutsForUser(UserID, startDate, endDate);
            if (workouts.Length == 0)
            {
                return null;
            }

            WorkoutSchedule workoutSchedule = new WorkoutSchedule(workouts, startDate);

            return workoutSchedule;
        }

        // Retrieves the most recent date of which a workout was performed by the user with a specificied workout type
        public DateTime? GetMostRecentDateOfWorkoutType(string userID, WorkoutType workoutType)
        {
            using (SqliteConnection connection =
                new SqliteConnection(connectionString))
            {
                connection.Open();

                string query = @"
                SELECT MAX(Date)
                FROM Workout
                WHERE WorkoutType = @WorkoutType
                AND UserID = @UserID
                AND Completed = 1;";

                using (SqliteCommand command =
                    new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@WorkoutType", workoutType.ToString());
                    command.Parameters.AddWithValue("@UserID", userID);

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        return null;
                    }

                    return StringToDate(result);
                }
            }
        }

        // USER-REP-BASED-SET CONJOINED WITH USER-TIMED-EXERCISE METHODS

        // Retrieves the most recent date of which an exercise was attempted by the user
        public DateTime? GetMostRecentExerciseDate(string userID, Exercise exercise)
        {
            // Accounts for either timed or rep-based exercises
            string tableName = exercise is RepBasedExercise ? "WorkoutRepBasedSet" : "WorkoutTimedExercise";

            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // Selects exercise which have been attempted with the latest date
                // but is before the current date, to ensure exercises part of current schedule do not get accounted for (in the case of a regeneration)
                string query = $@"
                    SELECT MAX(w.Date)
                    FROM {tableName} AS t
                    INNER JOIN Workout AS w
                    ON t.WorkoutID = w.WorkoutID
                    WHERE t.ExerciseID = @ExerciseID
                    AND w.UserID = @UserID
                    AND t.CompletionStatus IN ('Completed', 'Failed')
                    AND w.Date <= @CurrentDate;";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ExerciseID", exercise.ExerciseID);
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.Parameters.AddWithValue("@CurrentDate", DateToString(ApplicationClock.GetCurrentDate()));

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        return null;
                    }

                    return StringToDate(result);
                }
            }
        }

        // Retrieves number of times an exercise is fully completed by user since a specified date
        public int GetExerciseCompletionCount(string userID, Exercise exercise, DateTime startDate)
        {
            string tableName = exercise is RepBasedExercise? "WorkoutRepBasedSet" : "WorkoutTimedExercise";

            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // Counts number of exercises between 2 dates which have been completed
                // Sets are grouped together into exercises by WorkoutID, and if all sets are completed, then exercise has been fully completed
                string query = $@"
                SELECT COUNT(*)
                FROM (
                    SELECT w.WorkoutID
                    FROM {tableName} AS t
                    INNER JOIN Workout AS w
                    ON t.WorkoutID = w.WorkoutID

                    WHERE t.ExerciseID = @ExerciseID
                    AND w.UserID = @UserID
                    AND w.Date >= @StartDate
                    AND w.Date <= @EndDate

                    GROUP BY w.WorkoutID

                    HAVING COUNT(*) = SUM(
                        CASE WHEN t.CompletionStatus = 'Completed'
                        THEN 1 ELSE 0 END
                    )
                );";

                using (SqliteCommand command =
                    new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ExerciseID", exercise.ExerciseID);
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.Parameters.AddWithValue("@StartDate", DateToString(startDate));
                    command.Parameters.AddWithValue("@EndDate", DateToString(ApplicationClock.GetCurrentDate()));

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // Retrives the exercises associated with a specific workout record, identified by its WorkoutID
        public Exercise[] GetExercisesForWorkout(int workoutID)
        {
            // Combining both rep-based and timed exercises together
            RepBasedExercise[] repBasedExercises = GetRepBasedExercisesForWorkout(workoutID);
            TimedExercise[] timedExercises = GetTimedExercisesForWorkout(workoutID);

            Exercise[] exercises = new Exercise[repBasedExercises.Length + timedExercises.Length];

            int index = 0;

            foreach (var exercise in repBasedExercises)
            {
                exercises[index] = exercise;
                index++;
            }

            foreach (var exercise in timedExercises)
            {
                exercises[index] = exercise;
                index++;
            }

            return exercises;
        }


        // USER-REP-BASED-SET METHODS

        // Inserts an entire rep-based exercise to WorkoutRepBasedSet 
        public void AddRepBasedExerciseToWorkout(int workoutID, RepBasedExercise exercise, int difficultyIndex, int configurationIndex)
        {
            int ExerciseID = GetFieldFromKey<int>("Exercise", "Name", exercise.ExerciseName, "ExerciseID");

            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // Ensures all sets are inserted together, as a transaction ensures atomicity
                using (SqliteTransaction transaction = connection.BeginTransaction())
                {
                    string query = @"
                    INSERT INTO WorkoutRepBasedSet
                    (WorkoutID, ExerciseID, TargetWeight, TargetReps, RestDuration, CompletionStatus, DifficultyIndex, ConfigurationIndex)
                    VALUES
                    (@WorkoutID, @ExerciseID, @TargetWeight, @TargetReps, @RestDuration, @CompletionStatus, @DifficultyIndex, @ConfigurationIndex);

                    SELECT last_insert_rowid();";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@WorkoutID", workoutID);
                        command.Parameters.AddWithValue("@ExerciseID", ExerciseID);
                        command.Parameters.AddWithValue("@ExerciseOrder", 0);
                        command.Parameters.AddWithValue("@DifficultyIndex", difficultyIndex);
                        command.Parameters.AddWithValue("@ConfigurationIndex", configurationIndex);

                        // These fields are the same for all sets so can be declared outside of the foreach loop
                        var weightParameter = command.Parameters.Add("@TargetWeight", SqliteType.Real);
                        var repsParameter = command.Parameters.Add("@TargetReps", SqliteType.Integer);
                        var restParameter = command.Parameters.Add("@RestDuration", SqliteType.Integer);
                        var completedParameter = command.Parameters.Add("@CompletionStatus", SqliteType.Text);

                        // Insers each individual set's properties into the table
                        foreach (Set set in exercise.Sets)
                        {
                            string completionStatus = set.Completed.ToString();

                            weightParameter.Value = set.Weight;
                            repsParameter.Value = set.Reps;
                            restParameter.Value = set.RestDuration;
                            completedParameter.Value = completionStatus;

                            int setID = Convert.ToInt32(command.ExecuteScalar());
                            set.SetID(setID);
                        }
                    }

                    transaction.Commit();
                }
            }
        }

        // Retrieves the number of times an exercise has occured for a user since the Progress Analysis Algorithm changed its difficulty
        public int GetExerciseOccurrenceCountSinceDifficultyChange(
            int exerciseID, string userID, bool isTimed)
        {
            string tableName = isTimed ? "WorkoutTimedExercise" : "WorkoutRepBasedSet";

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                int latestDifficultyIndex = isTimed ? GetTimedDifficultyIndex(userID, exerciseID) : GetRepBasedDifficultyIndex(userID, exerciseID);

                // Count fully attempted exercise occurrences which have the same difficulty index
                // Ensures it only counts occurences before the current date so exercises part of current schedule don't get acounted for (in the case of a regeneration)
                // Sets grouped together into a single exercise using WorkoutID
                string countSQL = $@"
                SELECT COUNT(*)
                FROM (
                    SELECT e.WorkoutID
                    FROM {tableName} e

                    INNER JOIN Workout w
                        ON e.WorkoutID = w.WorkoutID

                    WHERE e.ExerciseID = @ExerciseID
                      AND e.DifficultyIndex = @DifficultyIndex
                      AND w.UserID = @UserID
                      AND w.Date <= @CurrentDate

                    GROUP BY e.WorkoutID

                    HAVING COUNT(*) = SUM(
                        CASE
                            WHEN e.CompletionStatus
                                 IN ('Completed', 'Failed')
                            THEN 1
                            ELSE 0
                        END
                    )
                );";

                using (var command = new SqliteCommand(countSQL, connection))
                {
                    command.Parameters.AddWithValue("@ExerciseID", exerciseID);
                    command.Parameters.AddWithValue("@DifficultyIndex", latestDifficultyIndex);
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.Parameters.AddWithValue("@CurrentDate", DateToString(ApplicationClock.GetCurrentDate()));

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // Retrieves an array containing number of completed and attempted sets for past occurences the user has had with a rep-based exercise, up until a limit
        // Returns 1D array structured as [exercise1.attemptedsets, exercise1.completedsets, exercise2.attemptedsets, exercise2.completedsets...]
        public int [] GetAttemptedAndCompletedSetsForExercises(int exerciseID, string userID, int occurenceLimit)
        {
            int difficultyIndex = GetRepBasedDifficultyIndex(userID, exerciseID);
            CustomLinkedList<int> occurences = new CustomLinkedList<int>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                SELECT AttemptedSets, CompletedSets
                FROM (
                    SELECT
                        wrs.WorkoutID,
                        w.Date AS WorkoutDate,

                        SUM(CASE
                            WHEN wrs.CompletionStatus = 'Completed'
                            THEN 1 ELSE 0
                        END) AS CompletedSets,

                        SUM(CASE
                            WHEN wrs.CompletionStatus IN ('Completed', 'Failed')
                            THEN 1 ELSE 0
                        END) AS AttemptedSets

                    FROM WorkoutRepBasedSet wrs

                    INNER JOIN Workout w
                        ON wrs.WorkoutID = w.WorkoutID

                    WHERE wrs.ExerciseID = @ExerciseID
                        AND w.UserID = @UserID
                        AND wrs.DifficultyIndex = @DifficultyIndex
                        AND w.Date <= @CurrentDate                     

                    GROUP BY wrs.WorkoutID

                    HAVING AttemptedSets = COUNT(*)

                    ORDER BY w.Date DESC, wrs.WorkoutID DESC
                    LIMIT @OccurenceLimit
                )
                ORDER BY WorkoutDate ASC, WorkoutID ASC";

                using (var command =
                    new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ExerciseID", exerciseID);
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.Parameters.AddWithValue("@OccurenceLimit", occurenceLimit);
                    command.Parameters.AddWithValue("@DifficultyIndex", difficultyIndex);
                    command.Parameters.AddWithValue("@CurrentDate", DateToString(ApplicationClock.GetCurrentDate()));

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            occurences.Append(Convert.ToInt32(reader["AttemptedSets"]));
                            occurences.Append(Convert.ToInt32(reader["CompletedSets"]));
                        }
                    }
                }
            }

            return occurences.ToArray();
        }

        // Retrieves an array containing number of failed and attempted sets for past occurences the user has had with a rep-based exercise
        // for which its set properties were last changed by the Progress Analysis algorithm using the same configuration index
        // Returns 1D array structured as [exercise1.attemptedsets, exercise1.failedsets, exercise2.attemptedsets, exercise2.failedsets...]
        public int[] GetSetFailiureOfExerciseWithConfiguration(int exerciseID, string userID, int configurationIndex)
        {
            
            CustomLinkedList<int> occurences = new CustomLinkedList<int>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                SELECT
                    wrs.WorkoutID,
                    COUNT(*) AS AttemptedSets,
                    SUM(CASE
                        WHEN wrs.CompletionStatus = 'Failed'
                        THEN 1 ELSE 0
                    END) AS FailedSets

                FROM WorkoutRepBasedSet wrs

                INNER JOIN Workout w
                    ON wrs.WorkoutID = w.WorkoutID

                WHERE wrs.ExerciseID = @ExerciseID
                    AND w.UserID = @UserID
                    AND wrs.ConfigurationIndex = @ConfigurationIndex

                GROUP BY wrs.WorkoutID

                HAVING COUNT(*) = SUM(CASE
                    WHEN wrs.CompletionStatus IN ('Completed', 'Failed')
                    THEN 1 ELSE 0
                END)

                ORDER BY w.Date ASC, wrs.WorkoutID ASC";

                using (var command =
                    new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@ExerciseID", exerciseID);

                    command.Parameters.AddWithValue(
                        "@UserID", userID);

                    command.Parameters.AddWithValue(
                        "@ConfigurationIndex", configurationIndex);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            occurences.Append(Convert.ToInt32(reader["AttemptedSets"]));
                            occurences.Append(Convert.ToInt32(reader["FailedSets"]));
                        }
                    }
                }
            }

            return occurences.ToArray();
            
        }

        // Retrieves properties of all rep-based exercises that the user has performed in the past
        public RepBasedExercise[] GetPreviousRepBasedExerciseTargets(int exerciseID, string userID)
        {
            // Used to group sets based on their rep-based exercise
            Dictionary<int, CustomLinkedList<Set>> workoutSets = new Dictionary<int, CustomLinkedList<Set>>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                SELECT wrs.WorkoutID, wrs.TargetWeight, wrs.TargetReps, wrs.RestDuration
                FROM WorkoutRepBasedSet wrs

                INNER JOIN Workout w ON wrs.WorkoutID = w.WorkoutID

                WHERE wrs.ExerciseID = @ExerciseID
                  AND w.UserID = @UserID
                  AND wrs.WorkoutID IN (
                      SELECT WorkoutID
                      FROM WorkoutRepBasedSet
                      WHERE ExerciseID = @ExerciseID
                      GROUP BY WorkoutID
                      HAVING COUNT(*) = SUM(
                          CASE WHEN CompletionStatus IN ('Completed', 'Failed')
                          THEN 1 ELSE 0 END
                      )
                  )

                ORDER BY w.Date DESC, wrs.WorkoutID DESC, wrs.WorkoutRepBasedSetID ASC;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ExerciseID", exerciseID);
                    command.Parameters.AddWithValue("@UserID", userID);

                    using (var reader = command.ExecuteReader())
                    {
                        //  Converts SQL data to Set object type
                        while (reader.Read())
                        {
                            int workoutID = Convert.ToInt32(reader["WorkoutID"]);

                            if (!workoutSets.ContainsKey(workoutID))
                                workoutSets[workoutID] = new CustomLinkedList<Set>();

                            workoutSets[workoutID].Append(new Set(
                                Convert.ToDouble(reader["TargetWeight"]),
                                Convert.ToInt32(reader["TargetReps"]),
                                Convert.ToDouble(reader["RestDuration"])
                            ));
                        }
                    }
                }
            }
            
            // Method should return list of rep based exercises
            CustomLinkedList<RepBasedExercise> previousExercises = new CustomLinkedList<RepBasedExercise>();

            // Generates rep based exercise object from set object data
            foreach (CustomLinkedList<Set> sets in workoutSets.Values)
            {
                RepBasedExercise exercise = new RepBasedExercise(
                    GetExerciseName(exerciseID),
                    GetExerciseDetails(exerciseID),
                    GetExerciseType(exerciseID),
                    GetExerciseMovementPattern(exerciseID),
                    GetExerciseTargetMuscle(exerciseID),
                    0,
                    sets.ToArray()
                );

                exercise.ExerciseID = exerciseID;
                previousExercises.Append(exercise);
            }
            return previousExercises.ToArray();
        }

        public void UpdateRepBasedSetCompletion(int setID, CompletionStatus completion)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                    UPDATE WorkoutRepBasedSet
                    SET CompletionStatus = @CompletionStatus
                    WHERE WorkoutRepBasedSetID = @WorkoutRepBasedSetID;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@CompletionStatus", completion.ToString());
                    command.Parameters.AddWithValue("@WorkoutRepBasedSetID", setID);

                    command.ExecuteNonQuery();
                }
            }
        }

        public Set[] GetSetsForWorkoutExercise(int workoutID, int exerciseID)
        {
            CustomLinkedList<Set> sets = new CustomLinkedList<Set>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                    string sql = @"
                    SELECT *
                    FROM WorkoutRepBasedSet
                    WHERE WorkoutID = @WorkoutID
                    AND ExerciseID = @ExerciseID
                    ORDER BY WorkoutRepBasedSetID ASC;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@WorkoutID", workoutID);
                    command.Parameters.AddWithValue("@ExerciseID", exerciseID);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double weight = Convert.ToDouble(reader["TargetWeight"]);
                            int reps = Convert.ToInt32(reader["TargetReps"]);
                            double restDuration = Convert.ToDouble(reader["RestDuration"]);
                            int setID = Convert.ToInt32(reader["WorkoutRepBasedSetID"]);
                            CompletionStatus completed = (CompletionStatus)Enum.Parse(typeof(CompletionStatus), reader["CompletionStatus"].ToString());

                            Set set = new Set(weight, reps, restDuration, completed);

                            set.SetID(setID);
                            set.UpdateWorkoutIDExerciseIDAndDB(workoutID, exerciseID, this);

                            sets.Append(set);
                        }
                    }
                }
            }

            return sets.ToArray();
        }

        public RepBasedExercise[] GetRepBasedExercisesForWorkout(int workoutID)
        {
            CustomLinkedList<RepBasedExercise> exercises = new CustomLinkedList<RepBasedExercise>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                SELECT DISTINCT e.*
                FROM WorkoutRepBasedSet s
                INNER JOIN Exercise e ON s.ExerciseID = e.ExerciseID
                WHERE s.WorkoutID = @WorkoutID;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@WorkoutID", workoutID);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int exerciseID = Convert.ToInt32(reader["ExerciseID"]);
                            string name = reader["Name"].ToString();
                            string details = reader["Details"].ToString();
                            ExerciseType exerciseType = (ExerciseType)Enum.Parse(typeof(ExerciseType), reader["ExerciseType"].ToString());
                            MovementPattern movementPattern = (MovementPattern)Enum.Parse(typeof(MovementPattern), reader["MovementPattern"].ToString());
                            MuscleGroup targetMuscle = (MuscleGroup)Enum.Parse(typeof(MuscleGroup), reader["TargetMuscle"].ToString());

                            Set[] sets = GetSetsForWorkoutExercise(workoutID, exerciseID);

                            RepBasedExercise exercise = new RepBasedExercise(name, details, exerciseType, movementPattern, targetMuscle, 0, sets);

                            exercise.ExerciseID = exerciseID;
                            exercise.UpdateDB(this);
                            exercise.setAssociatedWorkout(workoutID);
                            exercise.SetSecondaryMuscleGroupContributions();

                            if (sets.Length > 0 & sets.All(set => set.Completed != CompletionStatus.Pending))
                            {
                                exercise.RestoreCompletionStatus(CompletionStatus.Completed);
                            }

                            exercises.Append(exercise);
                        }
                    }
                }
            }

            return exercises.ToArray();
        }

        // WORKOUT-TIMED-EXERCISE METHODS
        public void AddTimedExerciseToWorkout(int workoutID, TimedExercise exercise, int difficultyIndex, int configurationIndex)
        {
            int ExerciseID = GetFieldFromKey<int>("Exercise", "Name", exercise.ExerciseName, "ExerciseID");
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                INSERT INTO WorkoutTimedExercise
                (WorkoutID, ExerciseID, TargetSpeed, Duration, RestDuration, CompletionStatus, DifficultyIndex, ConfigurationIndex) 
                VALUES             
                (@WorkoutID, @ExerciseID, @TargetSpeed, @Duration, @RestDuration, @CompletionStatus, @DifficultyIndex, @ConfigurationIndex);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@WorkoutID", workoutID);
                    command.Parameters.AddWithValue("@ExerciseID", ExerciseID);
                    command.Parameters.AddWithValue("@TargetSpeed", exercise.Speed);
                    command.Parameters.AddWithValue("@Duration", exercise.Duration);
                    command.Parameters.AddWithValue("@RestDuration", exercise.RestDuration);
                    command.Parameters.AddWithValue("@DifficultyIndex", difficultyIndex);
                    command.Parameters.AddWithValue("@ConfigurationIndex", configurationIndex);
                    command.Parameters.AddWithValue("@CompletionStatus", "Pending");
                    command.ExecuteNonQuery();
                }
            }
        }

        public int[] GetTimedExerciseCompletion(int exerciseID, string userID, int occurenceLimit)
        {
            int difficultyIndex = GetTimedDifficultyIndex(userID, exerciseID);
            CustomLinkedList<int> occurences = new CustomLinkedList<int>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                SELECT CompletionStatus
                FROM (
                    SELECT
                        wte.WorkoutID,
                        wte.CompletionStatus,
                        w.Date AS WorkoutDate

                    FROM WorkoutTimedExercise wte

                    INNER JOIN Workout w
                        ON wte.WorkoutID = w.WorkoutID

                    WHERE wte.ExerciseID = @ExerciseID
                        AND w.UserID = @UserID
                        AND wte.CompletionStatus IN ('Completed', 'Failed')
                        AND wte.DifficultyIndex = @DifficultyIndex
                        AND w.Date <= @CurrentDate

                    ORDER BY WorkoutDate DESC, wte.WorkoutID DESC
                    LIMIT @OccurenceLimit
                )
                ORDER BY WorkoutDate ASC, WorkoutID ASC";

                using (var command =
                    new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ExerciseID", exerciseID);
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.Parameters.AddWithValue("@OccurenceLimit", occurenceLimit);
                    command.Parameters.AddWithValue("@DifficultyIndex", difficultyIndex);
                    command.Parameters.AddWithValue("@CurrentDate", DateToString(ApplicationClock.GetCurrentDate()));

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string completionStatus =reader["CompletionStatus"].ToString();

                            occurences.Append(completionStatus == "Completed" ? 1 : 0);
                        }
                    }
                }
            }

            return occurences.ToArray();
        }

        public int[] GetTimedExerciseFailureWithConfiguration(int exerciseID, string userID, int configurationIndex)
        {
            CustomLinkedList<int> occurences = new CustomLinkedList<int>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                SELECT
                    CASE
                        WHEN wte.CompletionStatus = 'Failed'
                        THEN 1 ELSE 0
                    END AS Failed

                FROM WorkoutTimedExercise wte

                INNER JOIN Workout w
                    ON wte.WorkoutID = w.WorkoutID

                WHERE wte.ExerciseID = @ExerciseID
                  AND w.UserID = @UserID
                  AND wte.ConfigurationIndex = @ConfigurationIndex
                  AND wte.CompletionStatus IN ('Completed', 'Failed')

                ORDER BY w.Date ASC, wte.WorkoutID ASC";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ExerciseID", exerciseID);
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.Parameters.AddWithValue("@ConfigurationIndex", configurationIndex);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            occurences.Append(
                                Convert.ToInt32(reader["Failed"]));
                        }
                    }
                }
            }

            return occurences.ToArray();
        }

        public TimedExercise[] GetPreviousTimedExerciseTargets(int exerciseID, string userID)
        {
            CustomLinkedList<TimedExercise> previousExercises = new CustomLinkedList<TimedExercise>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                SELECT wte.TargetSpeed, wte.Duration, wte.RestDuration
                FROM WorkoutTimedExercise wte

                INNER JOIN Workout w ON wte.WorkoutID = w.WorkoutID

                WHERE wte.ExerciseID = @ExerciseID
                  AND w.UserID = @UserID
                  AND wte.CompletionStatus IN ('Completed', 'Failed')

                ORDER BY w.Date DESC, wte.WorkoutID DESC, wte.WorkoutTimedExerciseID DESC;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ExerciseID", exerciseID);
                    command.Parameters.AddWithValue("@UserID", userID);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TimedExercise exercise = new TimedExercise(
                                GetExerciseName(exerciseID),
                                GetExerciseDetails(exerciseID),
                                GetExerciseType(exerciseID),
                                GetExerciseMovementPattern(exerciseID),
                                GetExerciseTargetMuscle(exerciseID),
                                Convert.ToInt32(reader["RestDuration"]),
                                Convert.ToDouble(reader["TargetSpeed"]),
                                Convert.ToInt32(reader["Duration"])
                            );

                            exercise.ExerciseID = exerciseID;
                            previousExercises.Append(exercise);
                        }
                    }
                }
            }

            return previousExercises.ToArray();
        }

        public void UpdateTimedExerciseCompletion(int WorkoutID, int ExerciseID, CompletionStatus completion)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                UPDATE WorkoutTimedExercise
                SET CompletionStatus = @CompletionStatus
                WHERE WorkoutID = @WorkoutID AND ExerciseID = @ExerciseID";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@CompletionStatus", completion.ToString());
                    command.Parameters.AddWithValue("@WorkoutID", WorkoutID);
                    command.Parameters.AddWithValue("@ExerciseID", ExerciseID);

                    command.ExecuteNonQuery();
                }
            }
        }

        public TimedExercise[] GetTimedExercisesForWorkout(int workoutID)
        {
            CustomLinkedList<TimedExercise> exercises = new CustomLinkedList<TimedExercise>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                SELECT e.*, t.TargetSpeed, t.Duration,
                t.RestDuration, t.CompletionStatus
                FROM WorkoutTimedExercise t
                INNER JOIN Exercise e ON t.ExerciseID = e.ExerciseID
                WHERE t.WorkoutID = @WorkoutID;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@WorkoutID", workoutID);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int exerciseID = Convert.ToInt32(reader["ExerciseID"]);
                            string name = reader["Name"].ToString();
                            string details = reader["Details"].ToString();
                            ExerciseType exerciseType = (ExerciseType)Enum.Parse(typeof(ExerciseType), reader["ExerciseType"].ToString());
                            MovementPattern movementPattern = (MovementPattern)Enum.Parse(typeof(MovementPattern), reader["MovementPattern"].ToString());
                            MuscleGroup targetMuscle = (MuscleGroup)Enum.Parse(typeof(MuscleGroup), reader["TargetMuscle"].ToString());

                            int restDuration = Convert.ToInt32(reader["RestDuration"]);
                            double speed = Convert.ToDouble(reader["TargetSpeed"]);
                            int duration = Convert.ToInt32(reader["Duration"]);
                            CompletionStatus completed = (CompletionStatus)Enum.Parse(typeof(CompletionStatus), reader["CompletionStatus"].ToString());

                            TimedExercise exercise = new TimedExercise(name, details, exerciseType, movementPattern, targetMuscle, restDuration, speed, duration);

                            exercise.ExerciseID = exerciseID;
                            exercise.UpdateDB(this);
                            exercise.setAssociatedWorkout(workoutID);
                            exercise.SetSecondaryMuscleGroupContributions();
                            exercise.RestoreCompletionStatus(completed);

                            exercises.Append(exercise);
                        }
                    }
                }
            }

            return exercises.ToArray();
        }
    }
}


