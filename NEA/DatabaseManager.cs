using Microsoft.Data.Sqlite;
using NEA.Models.Entities;
using NEA.Models.LinkedLists;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace NEA
{

    // REMINDER:
    // MAKE GET GetUserAvailableEquipment() AND GetExerciseAvailableEquipment() RETURN A LIST OF DATA WITH THE ENUMERATION TYPE Equipment
    //Give GetMultiValuesInFieldFromKey() a more suitable name
    // FIX TABLE NAMES

    public class DatabaseManager
    {

        // Define the file name and connection string
        private const string DbFileName = "nea_database.db";
        private readonly string connectionString = $"Data Source={DbFileName}";

        public void InitializeDatabase()
        {
            // Creates the database file automatically if it doesn't exist
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // Creates USER table
                string CreateTables = @"
                 CREATE TABLE IF NOT EXISTS User (
                      UserID TEXT PRIMARY KEY UNIQUE,
                      Email TEXT NOT NULL UNIQUE,
                      PasswordHash TEXT NOT NULL,
                      DateCreated TEXT
                  );
              
                  CREATE TABLE IF NOT EXISTS Exercise (
                      ExerciseID INTEGER PRIMARY KEY AUTOINCREMENT,
                      Name TEXT NOT NULL,
                      ExerciseType TEXT NOT NULL,
                      MovementPattern TEXT NOT NULL,
                      TargetMuscle TEXT NOT NULL,
                      Details TEXT NOT NULL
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
                      DifficultyIndex INTEGER NOT NULL CHECK (DifficultyIndex > 0) ,
                      ConfigurationIndex INTEGER NOT NULL CHECK (DifficultyIndex > 0),
                      FOREIGN KEY (WorkoutID) REFERENCES Workout(WorkoutID), 
                      FOREIGN KEY (ExerciseID) REFERENCES Exercise(ExerciseID)
                  );

                  CREATE TABLE IF NOT EXISTS WorkoutTimedExercise (
                      WorkoutTimedExerciseID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                      WorkoutID INTEGER NOT NULL,
                      ExerciseID INTEGER NOT NULL ,
                      TargetWeight REAL NOT NULL,
                      TargetSpeed REAL NOT NULL,
                      Duration INTEGER NOT NULL ,
                      RestDuration INTEGER NOT NULL,
                      CompletionStatus TEXT NOT NULL,
                      DifficultyIndex INTEGER NOT NULL CHECK (DifficultyIndex > 0) ,
                      ConfigurationIndex INTEGER NOT NULL CHECK (DifficultyIndex > 0),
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
                      FOREIGN KEY (UserID) REFERENCES User(UserID), 
                      FOREIGN KEY (ExerciseID) REFERENCES Exercise(ExerciseID) 
                  );

                  CREATE TABLE IF NOT EXISTS UserTimedTargets (
                      UserTimedTargetsID INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                      UserID TEXT NOT NULL,
                      ExerciseID INTEGER NOT NULL,
                      Duration INTEGER NOT NULL CHECK (Duration > 0),
                      Weight REAL NOT NULL CHECK (Weight >= 0),
                      Speed REAL NOT NULL DEFAULT 0 CHECK (Speed >= 0),
                      RestDuration INT CHECK (RestDuration > 0),
                      FOREIGN KEY (UserID) REFERENCES User(UserID), 
                      FOREIGN KEY (ExerciseID) REFERENCES Exercise(ExerciseID) 
                  );";


                using (var command = new SqliteCommand(CreateTables, connection))
                {
                    command.ExecuteNonQuery();
                }
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "PRAGMA foreign_keys = ON;";
                    command.ExecuteNonQuery();
                }
            }
        }
        //UTILITY FUNCTIONS
        private DateTime StringToDate(object String)
        {  
            return DateTime.ParseExact(String.ToString(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        }

        private string DateToString(DateTime Date)
        {
            return Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        // GENERALISED DATABASE FUNCTIONS

        //Retrieves an element of data within a field for a record inside of a table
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

                    if (result != null && result != DBNull.Value)
                    {
                        return (T)Convert.ChangeType(result, typeof(T));
                    }

                    return default(T);
                }
            }
        }

        //Retrieves the primary key for a record in a table with 2 specific attributes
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

                    return result == null || result == DBNull.Value ? null: result.ToString();
                }
            }
        }
        //Retrieves an array of elements of data within a field for all records with a specific attribute
        private string[] GetMultiValuesInFieldFromKey(string table, string pkFieldName, string keyAttribute, string field)
        {
            CustomLinkedList<string> cells =
                new CustomLinkedList<string>();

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

        private string[] GetMultiValuesInFieldFrom2Keys(string table, string pkFieldName1, string keyAttribute1, string pkFieldName2, string keyAttribute2, string field)
        {
            CustomLinkedList<string> cells =
                new CustomLinkedList<string>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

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

                    return command.ExecuteScalar() != null;
                }
            }
        }

        // POTENTIALLY REMOVE THIS ONE
        private string GetMostRecentFieldValue(string table, string pkFieldName, string keyAttribute, string field, string orderByField)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // Validate identifiers against known table/column names
                // before inserting them into SQL.
                string sql = $@"
                SELECT ""{field}""
                FROM ""{table}""
                WHERE ""{pkFieldName}"" = @pk
                LIMIT 1;";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@pk", keyAttribute);

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return null;

                    return result.ToString();
                }
            }
        }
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

                    return command.ExecuteScalar() != null;
                }
            }
        }

        // USER METHODS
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

        public bool FindUser(string username)
        {
            return RecordExistsFromOneField("User", "UserID", username);
        }

        public bool FindEmailWithPassword(string email, string password)
        {
            return RecordExistsFrom2Fields("User", "Email", email, "PasswordHash", password);
        }

        public bool FindUsernameWithPassword(string username, string password)
        {
            return RecordExistsFrom2Fields("User", "UserID", username, "PasswordHash", password);
        }

        public DateTime GetUserDateCreated(string username)
        {
            return StringToDate(GetFieldFromKey<string>("User", "UserID", username, "DateCreated"));
        }

        public string GetUsernameFromEmail(string email)
        {
            return GetFieldFromKey<string>("User", "Email", email, "UserID");
        }

        public string GetEmailFromUsername(string username)
        {
            return GetFieldFromKey<string>("User", "UserID", username, "Email");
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

        public void AddExerciseRecord(string name, ExerciseType exerciseType, MovementPattern movementPattern, MuscleGroup targetMuscle, string details)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                INSERT INTO Exercise
                (Name, ExerciseType, MovementPattern, TargetMuscle, Details)
                VALUES
                (@Name, @ExerciseType, @MovementPattern, @TargetMuscle, @Details);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@ExerciseType", exerciseType.ToString());
                    command.Parameters.AddWithValue("@TargetMuscle", targetMuscle.ToString());
                    command.Parameters.AddWithValue("@Details", details);
                    command.Parameters.AddWithValue("@MovementPattern", movementPattern);

                    command.ExecuteNonQuery();
                }
            }
        }

        public string GetExerciseName(string ExerciseID)
        {
            return GetFieldFromKey<string>("Exercise", "ExerciseID", ExerciseID, "Name");
        }

        public ExerciseType GetExerciseType(string ExerciseID)
        {
            return (ExerciseType)Enum.Parse(typeof(ExerciseType), GetFieldFromKey<string>("Exercise", "ExerciseID", ExerciseID, "ExerciseType"));
        }

        public MovementPattern GetExerciseMovementPattern(string ExerciseID)
        {
            return (MovementPattern)Enum.Parse(typeof(MovementPattern), GetFieldFromKey<string>("Exercise", "ExerciseID", ExerciseID, "MovementPattern"));
        }

        public MuscleGroup GetExerciseTargetMuscle(string ExerciseID)
        {
            return (MuscleGroup)Enum.Parse(typeof(MuscleGroup), GetFieldFromKey<string>("Exercise", "ExerciseID", ExerciseID, "TargetMuscle"));
        }

        public string GetExerciseDetails(string ExerciseID)
        {
            return GetFieldFromKey<string>("Exercise", "ExerciseID", ExerciseID, "Details");
        }


        // USER-AVAILABLE-EQUIPMENT METHODS

        //Associates a piece of equipment with a user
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

        // Returns a list of all the available equipment the user has

        public Equipment[] GetUserAvailableEquipment(string userID)
        {
            return Array.ConvertAll(
                GetMultiValuesInFieldFromKey("UserAvailableEquipment", "UserID", userID, "Equipment"),
                value => (Equipment)Enum.Parse(typeof(Equipment), value)
            );
        }

        // EXERCISE-AVAILABLE-EQUIPMENT METHODS

        //Makes it so that an exercise supports / requires a piece of equipment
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

        // Returns a list of all the equipment for which an exercise supports 
        public Equipment[] GetExerciseAvailableEquipment(string exerciseID)
        {
            return Array.ConvertAll(
                GetMultiValuesInFieldFromKey("ExerciseAvailableEquipment", "ExerciseID", exerciseID, "Equipment"),
                value => (Equipment)Enum.Parse(typeof(Equipment), value)
            );
        }


        // USER-SET-TARGETS METHODS

        // Consider making one of the paramaters a set object, rather than splitting it into reps, weight and order
        public void AddUserSetTarget(string UserID, int ExerciseID, int Reps, float Weight, double RestDuration)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                INSERT INTO UserRepBasedSetTargets
                (UserID, ExerciseID, Reps, Weight, RestDuration)
                VALUES
                (@UserID, @ExerciseID, @Reps, @Weight, @RestDuration);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@ExerciseID", ExerciseID);
                    command.Parameters.AddWithValue("@Reps", Reps);
                    command.Parameters.AddWithValue("@Weight", Weight);
                    command.Parameters.AddWithValue("@RestDuration", RestDuration);

                    command.ExecuteNonQuery();
                }
            }
        }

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

        public Set[] GetTargetsForUserSets(string UserID, int ExerciseID)
        {
            int[] repetitions = Array.ConvertAll(GetMultiValuesInFieldFrom2Keys("UserRepBasedSetTargets", "ExerciseID", ExerciseID.ToString(), "UserID", UserID, "Reps"), int.Parse);
            double[] weight = Array.ConvertAll(GetMultiValuesInFieldFrom2Keys("UserRepBasedSetTargets", "ExerciseID", ExerciseID.ToString(), "UserID", UserID, "Weight"), double.Parse);
            double[] restDurations = Array.ConvertAll(GetMultiValuesInFieldFrom2Keys("UserRepBasedSetTargets", "ExerciseID", ExerciseID.ToString(), "UserID", UserID, "RestDuration"), double.Parse);
          
            Set[] Sets = new Set[repetitions.Length];
            for (int i = 0; i < repetitions.Length; i++)
            {
                Set set = new Set(weight[i], repetitions[i], restDurations[i]);
                Sets[i] = set;
            }
            return Sets;
        }

        // USER-TIMED-TARGETS METHODS
        public void AddUserTimedTarget(string UserID, int ExerciseID, int Duration, double Weight, double Speed, int restDuration)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                INSERT INTO UserTimedTargets
                (UserID, ExerciseID, Duration, Weight, Speed, RestDuration)
                VALUES
                (@UserID, @ExerciseID, @Duration, @Weight, @Speed, @RestDuration);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@ExerciseID", ExerciseID);
                    command.Parameters.AddWithValue("@Duration", Duration);
                    command.Parameters.AddWithValue("@Weight", Weight);
                    command.Parameters.AddWithValue("@Speed", Speed);
                    command.Parameters.AddWithValue("@RestDuration", restDuration);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateUserTimedTarget(string UserID, int ExerciseID, int Duration, double Weight, double Speed, double restDuration)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                UPDATE UserTimedTargets
                SET Duration = @Duration,
                    Weight = @Weight,
                    Speed = @Speed
                    RestDuration = @RestDuration
                WHERE UserID = @UserID AND ExerciseID = @ExerciseID)";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@ExerciseID", ExerciseID);
                    command.Parameters.AddWithValue("@Duration", Duration);
                    command.Parameters.AddWithValue("@Weight", Weight);
                    command.Parameters.AddWithValue("@Speed", Speed);
                    command.Parameters.AddWithValue("@RestDuration", restDuration);

                    command.ExecuteNonQuery();
                }
            }
        }

        // TO DO - MAKE TABLE ACOUNT FOR EXERCISE PATTERNS
        public TimedExercise GetTargetsForUserTimedExercise(string UserID, string ExerciseID)
        {
            string PK = GetKeyFromTwoFields("UserTimedTargets", "UserTimedTargetsID", "UserID", UserID, "ExerciseID", ExerciseID);
            double weight = GetFieldFromKey<double>("UserTimedTargets", "UserTimedTargetsID", PK, "Weight");
            double speed = GetFieldFromKey<double>("UserTimedTargets", "UserTimedTargetsID", PK, "Speed");
            int duration = GetFieldFromKey<int>("UserTimedTargets", "UserTimedTargetsID", PK, "Duration");
            int RestDuration = GetFieldFromKey<int>("UserTimedTargets", "UserTimedTargetsID", PK, "RestDuration");

            string exerciseName = GetExerciseName(ExerciseID);
            string exerciseDescription = GetExerciseDetails(ExerciseID);
            MuscleGroup exerciseTargetMuscle = GetExerciseTargetMuscle(ExerciseID);
            MovementPattern movementPattern = GetExerciseMovementPattern(ExerciseID);
            ExerciseType exerciseType = GetExerciseType(ExerciseID);

            TimedExercise timedExercise = new TimedExercise(exerciseName, exerciseDescription, exerciseType, movementPattern, exerciseTargetMuscle,
                RestDuration, weight, speed, duration);

            return timedExercise;
        }

        // WORKOUT METHODS

        public void AddWorkout(string UserID, DateTime Date, bool Completed, WorkoutType workoutType)
        {
            string sqlDateText = DateToString(Date);
            int Completed_Int = Completed ? 1 : 0;
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"

                INSERT INTO Workout
                (UserID, Date, Completed, WorkoutType)
                VALUES
                 (@UserID, @Date, @Completed, @workoutType);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@Date", sqlDateText);
                    command.Parameters.AddWithValue("@Completed", Completed_Int);
                    command.Parameters.AddWithValue("@workoutType", workoutType);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void RemoveWorkout(Workout workout, User user)
        {
           string workoutDate = Convert.ToString(workout.Date);
           string userID = user.UserID;
           int WorkoutID = Convert.ToInt16(GetKeyFromTwoFields("Workout", "WorkoutID", "Date", workoutDate, "UserID", userID));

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

        // USER-REP-BASED-SET CONJOINED WITH USER-TIMED-EXERCISE METHODS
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

        public DateTime? GetMostRecentExerciseDate(string userID, Exercise exercise)
        {

            string tableName = exercise is RepBasedExercise ? "WorkoutRepBasedExercise" : "WorkoutTimedExercise";

            using (SqliteConnection connection =
                new SqliteConnection(connectionString))
            {
                connection.Open();

                string query = @"
                SELECT MAX(w.Date)
                FROM @TableName AS t
                INNER JOIN Workout AS w
                ON t.WorkoutID = w.WorkoutID
                WHERE t.ExerciseID = @ExerciseID
                AND w.UserID = @UserID
                AND w.Completed = 1;";

                using (SqliteCommand command =
                    new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ExerciseID", exercise.ExerciseID);
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.Parameters.AddWithValue("@TableName", tableName);

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        return null;
                    }

                    return StringToDate(result);
                }
            }
        }

        public int GetExerciseCompletionCount(string userID, Exercise exercise, DateTime startDate)
        {
            string tableName = exercise is RepBasedExercise? "WorkoutRepBasedExercise" : "WorkoutTimedExercise";

            using (SqliteConnection connection =
                new SqliteConnection(connectionString))
            {
                connection.Open();

                string query = $@"
                SELECT COUNT(DISTINCT w.WorkoutID)
                FROM {tableName} AS t
                INNER JOIN Workout AS w
                ON t.WorkoutID = w.WorkoutID
                WHERE t.ExerciseID = @ExerciseID
                AND w.UserID = @UserID
                AND w.Completed = 1
                AND w.Date >= @StartDate
                AND w.Date <= @EndDate;";

                using (SqliteCommand command =
                    new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ExerciseID", exercise.ExerciseID);
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.Parameters.AddWithValue("@StartDate", startDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.Parameters.AddWithValue("@EndDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }


        // USER-REP-BASED-SET METHODS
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
                    (WorkoutID, ExerciseID, TargetWeight, TargetReps, ExerciseOrder,  RestDuration, CompletionStatus, DifficultyIndex, ConfigurationIndex) 
                    VALUES
                    (@WorkoutID, @ExerciseID, @TargetWeight, @TargetReps, @ExerciseOrder, @RestDuration, @CompletionStatus, @DifficultyIndex, @ConfigurationIndex);";

                    using (SqliteCommand command =
                        new SqliteCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@WorkoutID", workoutID);
                        command.Parameters.AddWithValue("@ExerciseID", ExerciseID);
                        command.Parameters.AddWithValue("@ExerciseOrder", 0);
                        command.Parameters.AddWithValue("@DifficultyIndex", difficultyIndex);
                        command.Parameters.AddWithValue("@ConfigurationIndex", configurationIndex);

                        var weightParameter = command.Parameters.Add("@TargetWeight", SqliteType.Real);
                        var repsParameter = command.Parameters.Add("@TargetReps", SqliteType.Integer);
                        var restParameter = command.Parameters.Add("@RestDuration", SqliteType.Integer);
                        var completedParameter = command.Parameters.Add("@CompletionStatus", SqliteType.Text);

                        foreach (Set set in exercise.Sets)
                        {
                            string completionStatus = set.Completed.ToString();

                            weightParameter.Value = set.Weight;
                            repsParameter.Value = set.Reps;
                            restParameter.Value = set.RestDuration;
                            completedParameter.Value = completionStatus;

                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }
        }


        public int GetExerciseOccurrenceCountSinceDifficultyChange(
            int exerciseID, string userID, bool isTimed)
        {
            string tableName = isTimed ? "WorkoutTimedExercise" : "WorkoutRepBasedSet";

            string tableID = isTimed ? "WorkoutTimedExerciseID" : "WorkoutRepBasedSetID";

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // Find the latest DifficultyIndex for user's exercise
                string latestDifficultySQL = $@"
                SELECT e.DifficultyIndex
                FROM {tableName} e

                INNER JOIN Workout w
                    ON e.WorkoutID = w.WorkoutID

                WHERE e.ExerciseID = @ExerciseID
                    AND w.UserID = @UserID

                ORDER BY w.Date DESC,
                    e.WorkoutID DESC,
                    e.{tableID} DESC

                LIMIT 1;";

                int latestDifficultyIndex;

                using (var command =
                    new SqliteCommand(latestDifficultySQL, connection))
                {
                    command.Parameters.AddWithValue("@ExerciseID", exerciseID);
                    command.Parameters.AddWithValue("@UserID", userID);

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return 0;

                    latestDifficultyIndex = Convert.ToInt32(result);
                }

                // Count fully attempted exercise occurrences using that DifficultyIndex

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
                    command.Parameters.AddWithValue(
                        "@DifficultyIndex", latestDifficultyIndex);
                    command.Parameters.AddWithValue("@UserID", userID);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // Returns 1D array structured as [exercise1.attemptedsets, exercise1.completedsets, exercise2.attemptedsets, exercise2.completedsets...]
        public int [] GetAttemptedAndCompletedSetsForExercises(int exerciseID, string userID, int occurenceLimit)
        {
            CustomLinkedList<int> occurences = new CustomLinkedList<int>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                SELECT AttemptedSets, CompletedSets
                FROM (
                    SELECT
                        wrs.WorkoutID,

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

                    GROUP BY wrs.WorkoutID

                    HAVING AttemptedSets = COUNT(*)

                    ORDER BY wrs.WorkoutID DESC
                    LIMIT @OccurenceLimit
                )
                ORDER BY WorkoutID ASC;";

                using (var command =
                    new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue(
                        "@ExerciseID", exerciseID);

                    command.Parameters.AddWithValue(
                        "@UserID", userID);

                    command.Parameters.AddWithValue(
                        "@OccurenceLimit", occurenceLimit);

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

        // Returns 1D array structured as [exercise1.attemptedsets, exercise1.failedsets, exercise2.attemptedsets, exercise2.failedsets...]
        public int[] GetSetFailiureOfExerciseWithConfiguration(int exerciseID, string userID, int configurationIndex)
        {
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

                    ORDER BY wrs.WorkoutID ASC";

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
                (WorkoutID, ExerciseID, TargetWeight, TargetSpeed, Duration, RestDuration, CompletionStatus, DifficultyIndex, ConfigurationIndex) 
                VALUES             
                (@WorkoutID, @ExerciseID, @TargetWeight, @TargetSpeed, @Duration, @RestDuration, @CompletionStatus, @DifficultyIndex, @ConfigurationIndex);";

                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@WorkoutID", workoutID);
                    command.Parameters.AddWithValue("@ExerciseID", ExerciseID);
                    command.Parameters.AddWithValue("@TargetWeight", exercise.Weight);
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

        public int[] GetTimedExerciseCompletion(
            int exerciseID, string userID, int occurenceLimit)
        {
            CustomLinkedList<int> occurences = new CustomLinkedList<int>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sql = @"
                SELECT CompletionStatus
                FROM (
                    SELECT
                        wte.WorkoutID,
                        wte.CompletionStatus

                    FROM WorkoutTimedExercise wte

                    INNER JOIN Workout w
                        ON wte.WorkoutID = w.WorkoutID

                    WHERE wte.ExerciseID = @ExerciseID
                      AND w.UserID = @UserID
                      AND wte.CompletionStatus IN ('Completed', 'Failed')

                    ORDER BY wte.WorkoutID DESC
                    LIMIT @OccurenceLimit
                )
                ORDER BY WorkoutID ASC;";

                using (var command =
                    new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ExerciseID", exerciseID);

                    command.Parameters.AddWithValue("@UserID", userID);

                    command.Parameters.AddWithValue("@OccurenceLimit", occurenceLimit);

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

                ORDER BY wte.WorkoutID ASC;";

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
    }
}


