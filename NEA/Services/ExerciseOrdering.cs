using NEA.Models.Entities;
using NEA.Models.LinkedLists;
using NEA.Properties;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime;
using System.Windows.Forms;

namespace NEA.Services
{
    public static class ExerciseOrdering
    {
        private static DatabaseManager db;
        public static void SendDatabase(DatabaseManager DB)
        {
            db = DB;
        }
        public static Exercise[] RunAlgorithm(Exercise[] exercises, UserSettings settings)
        {
            exercises.Shuffle();

            Dictionary<MainMuscleGroup, CustomLinkedList<Exercise>> exercisesGrouped = new Dictionary<MainMuscleGroup, CustomLinkedList<Exercise>>();

            foreach(var exercise in exercises)
            {
                MainMuscleGroup mainMuscleGroup = EnumDefinitions.GetMainMuscleGroup(exercise.TargetMuscle);
                if (exercisesGrouped.ContainsKey(mainMuscleGroup)) 
                {
                    exercisesGrouped[mainMuscleGroup] = new CustomLinkedList<Exercise>();
                }
                exercisesGrouped[mainMuscleGroup].Append(exercise);
            }

            CustomLinkedList<Exercise> exercisesOrdered = new CustomLinkedList<Exercise>();

            foreach(var muscleGroup in exercisesGrouped.Keys)
            {
                Exercise [] muscleGroupExercises = exercisesGrouped[muscleGroup].ToArray();
                foreach (var exercise in muscleGroupExercises)
                {
                    if (muscleGroup == settings.MainMuscleGroupPriority)
                    {
                        exercisesOrdered.Prepend(exercise);
                    }
                    else
                    {
                        exercisesOrdered.Append(exercise);
                    }
                }
            }

            return exercisesOrdered.ToArray();
        }
    }
}
