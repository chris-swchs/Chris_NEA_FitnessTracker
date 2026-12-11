using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA.Models.Entities
{
    public class Exercise
    {
        // Properties of exercise class

        // Entity properties
        public int AssociatedWorkoutID { get; protected set; }
        public int RestDuration { get; set; }
        public DatabaseManager db { get; protected set; }
        public Dictionary<MuscleGroup, double> SecondaryMuscleGroups { get; protected set; }
        public CompletionStatus Completed { get; protected set; }

        // Database-derived properties
        public int ExerciseID { get; set; }
        public string ExerciseName { get; set; }
        public string ExerciseDescription { get; set; }
        public ExerciseType ExerciseType { get; set; }
        public MovementPattern MovementPattern { get; set; }
        public MuscleGroup TargetMuscle { get; set; }

        // Constructor
        public Exercise(string exerciseName, string exerciseDescription, ExerciseType exerciseType, MovementPattern movementPattern, MuscleGroup targetMuscle, int restDuration)
        {
            ExerciseName = exerciseName;
            ExerciseDescription = exerciseDescription;
            ExerciseType = exerciseType;
            TargetMuscle = targetMuscle;
            RestDuration = restDuration;
            MovementPattern = movementPattern;
            Completed = CompletionStatus.Pending;
        }

        // give exercise object database reference when necessary
        public void UpdateDB(DatabaseManager dB)
        {
            db = dB;
        }

        //Give the associated workout id when necessary
        public void setAssociatedWorkout(int workoutID)
        {
            AssociatedWorkoutID = workoutID;
        }

        // Set how much secondary muscle groups get influencd within an exercise
        // This is a method because every exercise object instantiated in program does not always require secondary muscle groups 
        public void SetSecondaryMuscleGroupContributions()
        {
            Dictionary<MuscleGroup, double> contributions;

            // Retrieves the defined secondary muscle group contributions from ExerciseSecondaryMuscleDefinitions
            if (ExerciseSecondaryMuscleDefinitions.SecondaryMuscleGroups.TryGetValue(
                 db.GetExerciseID(ExerciseName), out contributions))
            {
                SecondaryMuscleGroups = new Dictionary<MuscleGroup, double>(contributions);
            }
            // Make secondary muscle groups an empty dictionary, so it is  not null and instead considered as empty.
            else
            {
                SecondaryMuscleGroups = new Dictionary<MuscleGroup, double>();
            }
        }

        // Setter function for completed property -> completed
        public virtual void MarkCompleted()
        {
            Completed = CompletionStatus.Completed;
        }

        // Setter function for completed property -> failed
        public virtual void MarkFailed()
        {
            Completed = CompletionStatus.Failed;
        }

        // Setter function for completed property -> any value
        public void RestoreCompletionStatus(CompletionStatus completed)
        {
            Completed = completed;
        }

        // Design section defines a compound exercise as having 2 secondary muscle groups being influenced - checks if this condition is true
        public bool isCompound()
        {
            return SecondaryMuscleGroups.Count > 2;
        }

        // Base function for retrieving the estimated duration of an exercise
        public virtual double GetEstimatedDuration()
        {
            return 90.0;
        }
    }
}
