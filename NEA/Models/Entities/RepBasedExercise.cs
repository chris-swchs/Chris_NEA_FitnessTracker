using NEA.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA.Models.Entities
{
    // Child class of base class Exercise - inherits its fields, properties, and methods
    public class RepBasedExercise : Exercise
    {
        // unique property - sets are defined to only exist for rep-based exercises
        public Set[] Sets { get; private set; }

        // inherits base exercise class constructor
        public RepBasedExercise(string exerciseName, string exerciseDescription, ExerciseType exerciseType, MovementPattern movementPattern, MuscleGroup targetMuscle, int restDuration, Set[] sets)
            : base(exerciseName, exerciseDescription, exerciseType, movementPattern, targetMuscle, restDuration)
        {
            Sets = sets;
        }

        // Retrieve number of attempted sets
        public int GetAttemptedSetCount()
        {
            int attemptedCount = 0;
            foreach (Set set in Sets)
            {
                // if not pending, either is completed or failed, meaning it has been attempted
                if (set.Completed != CompletionStatus.Pending)
                {
                    attemptedCount++;
                }
            }
            return attemptedCount;
        }  

        // Setter function for sets
        public void UpdateSets(Set[] sets)
        {
            Sets = sets;
            UpdateSetsWorkoutIDsAndDB();
        }

        // Update set workout IDs and database reference when necessary
        private void UpdateSetsWorkoutIDsAndDB()
        {
            foreach (Set set in Sets)
            {
                set.UpdateWorkoutIDExerciseIDAndDB(AssociatedWorkoutID, ExerciseID, db);
            }
        }

        // Retrieve the estimated duration of a rep-based exercise
        public override double GetEstimatedDuration()
        {
            double duration = 0;
            if (Sets.Length > 0)
            {  
                // Accumulates duration by each set
                foreach (Set set in Sets)
                {
                    duration = duration + (set.Reps * 2) + (set.RestDuration);
                }
                return duration;
            }
            // if no sets exist (no records of exercise targets found for user), use a default value of 300 seconds
            return 300;
        }
    }
}

