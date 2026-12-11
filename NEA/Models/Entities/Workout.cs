using NEA.Models.LinkedLists;
using NEA.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace NEA.Models.Entities
{  
    // Workout automatically set as completed at end of day - otherwise when user marks it as completed themselves
    public class Workout
    {
        // Properties of workout class

        // Entity properties
        public Exercise[] Exercises { get; private set; }
        public DatabaseManager db { get; private set; }   
        
        // Database-derived properties
        public int WorkoutID { get; private set; }
        public WorkoutType Workout_WorkoutType { get; private set; }
        public bool Completed { get; private set; }
        public DateTime Date { get; private set; }

        // Constructor
        public Workout(int workoutID, WorkoutType workoutType, DateTime date, Exercise[] exercises, DatabaseManager DB, bool completed = false)
        {
            Workout_WorkoutType = workoutType;
            Date = date;
            Exercises = exercises;
            WorkoutID = workoutID;
            db = DB;
            Completed = completed;
        }
        
        // Marks exercise as completed and updates workout record in database
        public void MarkAsCompleted()
        {
            Completed = true;
            db.UpdateWorkoutCompletion(WorkoutID, Completed);
        }

        // Checks if workout has actually been completed - all exercises inside are required to have been completed
        public void CheckWorkoutCompleted()
        {
            bool completed = true;

            // check if every exercise has been completed
            foreach(Exercise exercise in Exercises)
            {
                if (exercise.Completed == CompletionStatus.Pending) 
                {
                    completed = false;
                }
            }

            if (completed == true)
            {
                MarkAsCompleted();
            }
        }

        // Check if user has attempted to do a workout
        public bool HasBeenAttempted()
        {
            foreach (Exercise exercise in Exercises)
            {
                if (exercise is RepBasedExercise repbasedExercise)
                {
                    // returns workout attempted if at least one set of any exercise has been competed / attempted
                    foreach (Set set in repbasedExercise.Sets)
                    {
                        if (set.Completed != CompletionStatus.Pending)
                        {
                            return true;
                        }
                    }
                }

                // returns exercise attempted if at least one set of any exercise has been competed / attempted
                else if (exercise is TimedExercise timedExercise)
                {
                    if (timedExercise.Completed != CompletionStatus.Pending)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
