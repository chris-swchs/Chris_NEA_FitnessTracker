using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA.Models.Entities
{
    public class Set
    {
        // Properties of set class

        private DatabaseManager db;
        public int AssociatedWorkoutID { get; set; }
        public int AssociatedExerciseID { get; set; }
        public int WorkoutRepBasedSetID { get; private set; }
        public double Weight { get; set; }
        public int Reps { get; set; }
        public double RestDuration { get; set; }
        public CompletionStatus Completed { get; private set; }

        // Constructor
        public Set(double weight, int reps, double restDuration, CompletionStatus completed = CompletionStatus.Pending)
        {
            Weight = weight;
            Reps = reps;
            RestDuration = restDuration;
            Completed = completed;
        }

        // Give the set a reference to its associated exercise, workout, and the main data base file
        public void UpdateWorkoutIDExerciseIDAndDB (int workoutID, int exerciseID, DatabaseManager dB)
        {
            AssociatedWorkoutID = workoutID;
            AssociatedExerciseID = exerciseID;
            db = dB;
        }

        // Give reference to database ID
        public void SetID(int setID)
        {
            WorkoutRepBasedSetID = setID;
        }

        // Mark set as completed and within its record in WorkoutRepBasedSets
        public void MarkCompleted()
        {
            Completed = CompletionStatus.Completed;
            db.UpdateRepBasedSetCompletion(WorkoutRepBasedSetID, Completed);
            
        }

        // Mark set as completed and within  its record in WorkoutRepBasedSets
        public void MarkFailed()
        {
            Completed = CompletionStatus.Failed;
            db.UpdateRepBasedSetCompletion(WorkoutRepBasedSetID, Completed);
        }
    }
}
