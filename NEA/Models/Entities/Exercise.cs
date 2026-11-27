using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA.Models.Entities
{
    public class Exercise
    {
        public int ExerciseID { get; set; }
        public string ExerciseName { get; set; }
        public string ExerciseDescription { get; set; }
        public ExerciseType ExerciseType { get; set; }
        public MovementPattern MovementPattern { get; set; }
        public MuscleGroup TargetMuscle {  get; set; }
        public CompletionStatus Completed { get; private set; }
        public int RestDuration { get; set; }

        public Dictionary<MuscleGroup, double> SecondaryMuscleGroups { get; private set; }
        public Exercise(string exerciseName, string exerciseDescription, ExerciseType exerciseType, MovementPattern movementPattern, MuscleGroup targetMuscle, int restDuration)
        {
            ExerciseName = exerciseName;
            ExerciseDescription = exerciseDescription;
            ExerciseType = exerciseType;
            TargetMuscle = targetMuscle;
            RestDuration = restDuration;
            MovementPattern = movementPattern;
            Completed = CompletionStatus.Pending;

            Dictionary<MuscleGroup, double> contributions;

            if (ExerciseSecondaryMuscleDefinitions.SecondaryMuscleGroups.TryGetValue(
                exerciseName, out contributions))
            {
                SecondaryMuscleGroups =
                    new Dictionary<MuscleGroup, double>(contributions);
            }
            else
            {
                SecondaryMuscleGroups = new Dictionary<MuscleGroup, double>();
            }
        }


        public void MarkCompleted()
        {
            Completed = CompletionStatus.Completed;
        }
        public void MarkFailed()
        {
            Completed = CompletionStatus.Failed;
        }

        public bool isCompound()
        {
            return SecondaryMuscleGroups.Count >= 2;
        }

        public virtual double GetEstimatedDuration()
        {
            return 5.0;
        }
    }
}
