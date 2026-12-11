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
            // randomise exercises - ensure no underlying patterns emerge
            exercises.Shuffle();

            // dictionary holds the exercices in a format which groups them together by main muscle group 
            Dictionary<MainMuscleGroup, CustomLinkedList<Exercise>> exercisesGrouped = new Dictionary<MainMuscleGroup, CustomLinkedList<Exercise>>();

            foreach(var exercise in exercises)
            {
                // retrieving the main muscle group for which exercise's target sub-muscle group belongss to
                MainMuscleGroup mainMuscleGroup = EnumDefinitions.GetMainMuscleGroup(exercise.TargetMuscle);

                // if main muscle group does not already exist for exercise, then create it
                if (!exercisesGrouped.ContainsKey(mainMuscleGroup)) 
                {
                    exercisesGrouped[mainMuscleGroup] = new CustomLinkedList<Exercise>();
                }

                //assign exercise to its corresponding main muscle group
                exercisesGrouped[mainMuscleGroup].Append(exercise);
            }

            // holds the final ordered result
            CustomLinkedList<Exercise> exercisesOrdered = new CustomLinkedList<Exercise>();
            
            // converting exercises currently held in dictionary to a suitable array of ordered exercises
            foreach(var muscleGroup in exercisesGrouped.Keys)
            {
                // retrieving exercises associated with a main muscle group
                Exercise [] muscleGroupExercises = exercisesGrouped[muscleGroup].ToArray();

                foreach (var exercise in muscleGroupExercises)
                {
                    // exercises with priority main muscle group must be appended first 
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

            // return final ordered result as array
            return exercisesOrdered.ToArray();
        }
    }
}
