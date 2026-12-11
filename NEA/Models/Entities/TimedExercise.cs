using NEA.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA.Models.Entities
{
    // Child class of base class Exercise - inherits its fields, properties, and methods
    public class TimedExercise : Exercise
    {
        // unique properties for timed exercises
        public int Duration { get; set; }
        public double Speed { get; set; }

        // inherits base exercise class constructor
        public TimedExercise(string exerciseName, string exerciseDescription, ExerciseType exerciseType, MovementPattern movementPattern, MuscleGroup targetMuscle, int restDuration, double speed, int duration)
            : base(exerciseName, exerciseDescription, exerciseType, movementPattern, targetMuscle, restDuration)
        {
            Duration = duration;
            Speed = speed;
        }

        // Retrieve the estimated duration of a timed exercise
        public override double GetEstimatedDuration()
        {
           // if exercise has no duration (no records of exercise targets found for user), use a default value of 150 seconds
            if (Duration == 0)
            {
                return 150;
            }

            return Duration + RestDuration;
        }

        // Overides base exercise class MarkCompleted/Failed methods to ensure completion value gets updated to database
        // For rep based exercises, the individual sets completion status gets updated in the database, not the exercise itself
        public override void MarkCompleted()
        {
            base.MarkCompleted();
            db.UpdateTimedExerciseCompletion(AssociatedWorkoutID, ExerciseID, Completed);  
        }

        public override void MarkFailed()
        {
            base.MarkFailed();
            db.UpdateTimedExerciseCompletion(AssociatedWorkoutID, ExerciseID, Completed);
        }
    }
}
