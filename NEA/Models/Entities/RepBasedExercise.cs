using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA.Models.Entities
{
    public class RepBasedExercise : Exercise
    {
        public Set[] Sets { get; private set; }

        public RepBasedExercise(string exerciseName, string exerciseDescription, ExerciseType exerciseType, MovementPattern movementPattern, MuscleGroup targetMuscle, int restDuration, Set[] sets)
            : base(exerciseName, exerciseDescription, exerciseType, movementPattern, targetMuscle, restDuration)
        {
            Sets = sets;
        }

        public int GetCompletedSetCount()
        {
            int completedCount = 0;
            foreach (Set set in Sets)
            {
                if (set.Completed == CompletionStatus.Completed)
                {
                    completedCount++;
                }
            }
            return completedCount;
        }

        public override double GetEstimatedDuration()
        {
            double duration = 0;
            foreach (Set set in Sets)
            {
                duration = duration + (set.Reps * 1) + (set.RestDuration);
            }
            return duration;
        }
    }
}

