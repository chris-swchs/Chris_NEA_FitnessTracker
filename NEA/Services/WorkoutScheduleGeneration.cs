using NEA.Models.Entities;
using NEA.Properties;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Windows.Forms;
using System.Xml.Schema;
using System.Linq;
using static NEA.Services.ApplicationClock;

namespace NEA.Services
{
    public static class WorkoutScheduleGeneration  
    {
        private static DatabaseManager db;

        public static void SendDatabase(DatabaseManager DB)
        {
            db = DB;
        }

        private static readonly Func<int, double> CalculateMaximumVariation = regenerationCount => Math.Min(1.5, 0.5 + regenerationCount * 0.25);

        private static Dictionary<DateTime, WorkoutType> CalculateTimes(Dictionary<DateTime, WorkoutType> availableTimes, int preferredTrainingDays)
        {
            Dictionary<DateTime, WorkoutType> NewTimes1 = new Dictionary<DateTime, WorkoutType>(availableTimes);

            foreach (var timeSlot in availableTimes)
            {
                if (timeSlot.Key.Date < GetCurrentDate().Date)
                {
                    NewTimes1.Remove(timeSlot.Key);
                }
            }

            Dictionary<DateTime, WorkoutType> NewTimes2 = new Dictionary<DateTime, WorkoutType>(NewTimes1);

            int timeSlotIndex = 0;

            foreach (var timeSlot in NewTimes1.OrderBy(slot => slot.Key))
            {
                if (timeSlotIndex + 1 > preferredTrainingDays)
                {
                    NewTimes2.Remove(timeSlot.Key);
                }

                timeSlotIndex++;
            }

            return NewTimes2;
        }

        private static void RemoveRegeneratableWorkoutsFromDB(WorkoutSchedule workoutSchedule)
        {
            if (workoutSchedule == null)
            {
                return;
            }

            foreach (var workout in workoutSchedule.GetWorkouts())
            {
                if (CanRegenerateWorkout(workout))
                {
                    db.RemoveWorkout(workout.WorkoutID);
                }
            }
        }
        private static bool CanRegenerateWorkout(Workout workout)
        {
            return workout.Date.Date >= GetCurrentDate().Date & !workout.Completed & !workout.HasBeenAttempted();
        }

        public static void GenerateWorkoutSchedule(User user, Dictionary<DateTime, WorkoutType> availableTimes, RegenerationReason regenerationReason)
        {

            UserSettings userSettings = user.Settings;

            if (regenerationReason == RegenerationReason.ExerciseSelection)
            {
                userSettings.ExerciseSelectionRegenerationCount += 1;
            }
            if (regenerationReason == RegenerationReason.WorkoutTypeSelection)
            {
                userSettings.WorkoutTypeSelectionRegenerationCount += 1;
            }
            if (regenerationReason == RegenerationReason.ExerciseWorkoutTypeSelection)
            {
                userSettings.WorkoutTypeSelectionRegenerationCount += 1;
                userSettings.ExerciseSelectionRegenerationCount += 1;
            }

            double maximumVarianceExerciseSelection = CalculateMaximumVariation(userSettings.ExerciseSelectionRegenerationCount);
            double maximumVarianceWorkoutTypeSelection = CalculateMaximumVariation(userSettings.WorkoutTypeSelectionRegenerationCount);

            WorkoutSchedule currentWorkoutSchedule = user.CurrentWorkoutSchedule;

            Workout[] previousWorkouts = currentWorkoutSchedule != null ? currentWorkoutSchedule.GetWorkouts() : new Workout[0];

            Dictionary<DateTime, WorkoutType> preservedWorkoutSlots = new Dictionary<DateTime, WorkoutType>();
            Dictionary<DateTime, WorkoutType> previousScheduleSlots = new Dictionary<DateTime, WorkoutType>();
            Dictionary<DateTime, WorkoutType> newAvailableTimes = new Dictionary<DateTime, WorkoutType>(availableTimes);

            int preservedWorkoutCount = 0;

            foreach (var workout in previousWorkouts)
            {
                if (!CanRegenerateWorkout(workout))
                {
                    preservedWorkoutCount++;
                    preservedWorkoutSlots[workout.Date] = workout.Workout_WorkoutType;

                    foreach (var slot in availableTimes)
                    {
                        if (slot.Key.Date == workout.Date.Date)
                        {
                            newAvailableTimes.Remove(slot.Key);
                        }
                    }
                }
                else
                {
                    previousScheduleSlots[workout.Date] = workout.Workout_WorkoutType;
                }
            }

            int remainingTrainingDays = Math.Max(0, user.Settings.PreferredTrainingDays - preservedWorkoutCount);

            Dictionary<DateTime, WorkoutType> workoutSlots = CalculateTimes(newAvailableTimes, remainingTrainingDays);

            workoutSlots = WorkoutTypeSelection.RunAlgorithm(user, workoutSlots, previousScheduleSlots, preservedWorkoutSlots, maximumVarianceWorkoutTypeSelection);

            Workout[] workouts = new Workout[workoutSlots.Count + preservedWorkoutCount];

            int workoutIndex = 0;

            foreach (var workout in previousWorkouts)
            {
                if (!CanRegenerateWorkout(workout))
                {
                    workouts[workoutIndex] = workout;
                    workoutIndex++;
                }
            }

            RemoveRegeneratableWorkoutsFromDB(currentWorkoutSchedule);

            foreach (var slot in workoutSlots)
            {
                int workoutID = db.AddWorkout(user.UserID, slot.Key, slot.Value);

                MuscleGroup[] muscleGroups = EnumDefinitions.GetMuscleGroupsFromMultipleMains(EnumDefinitions.GetWorkoutTypeMainMuscleGroups(slot.Value));
                Exercise[] exercises = ExerciseSelection.RunAlgorithm(user, slot.Value, muscleGroups, currentWorkoutSchedule, maximumVarianceExerciseSelection);

                foreach (var exercise in exercises)
                {
                    exercise.setAssociatedWorkout(workoutID);
                    if (exercise is  RepBasedExercise repbasedExercise)
                    {
                        Set[] targets = db.GetTargetsForUserSets(user.UserID, repbasedExercise.ExerciseID);

                        if (targets != null)
                        {
                            repbasedExercise.UpdateSets(targets);
                        } 
                        else
                        {
                            targets = FirstTimeExerciseHandling.RunAlgorithmForRepbased(repbasedExercise);
                            
                            repbasedExercise.UpdateSets(targets);

                            foreach (Set set in targets)
                            {
                                db.AddUserSetTarget(user.UserID, repbasedExercise.ExerciseID, set.Reps, set.Weight, set.RestDuration, 0, 0);
                            }

                        }

                        db.AddRepBasedExerciseToWorkout(workoutID, repbasedExercise,
                             db.GetRepBasedDifficultyIndex(user.UserID, exercise.ExerciseID),
                             db.GetRepBasedConfigurationIndex(user.UserID, exercise.ExerciseID));

                    }
                    else if (exercise is TimedExercise timedExercise)
                    {
                        TimedExercise targets = db.GetTargetsForUserTimedExercise(user.UserID, timedExercise.ExerciseID);

                        if (targets != null)
                        {
                            timedExercise = targets;
                        } 
                        else
                        {
                            timedExercise = FirstTimeExerciseHandling.RunAlgorithmForTimed(timedExercise);

                            db.AddUserTimedTarget(user.UserID, timedExercise.ExerciseID, timedExercise.Duration, timedExercise.Speed, timedExercise.RestDuration);
                        }

                        timedExercise.setAssociatedWorkout(workoutID);

                        exercises[Array.IndexOf(exercises, exercise)] = timedExercise;

                        db.AddTimedExerciseToWorkout(workoutID, timedExercise,
                             db.GetTimedDifficultyIndex(user.UserID, exercise.ExerciseID),
                             db.GetTimedConfigurationIndex(user.UserID, exercise.ExerciseID));
                    }
                }
                workouts[workoutIndex] = new Workout(workoutID, slot.Value, slot.Key, exercises, db, false);
                workoutIndex++;
            }

            workouts = workouts.OrderBy(workout => workout.Date).ToArray();
            WorkoutSchedule workoutSchedule = new WorkoutSchedule(workouts, ApplicationClock.GetCurrentDate());

            user.UpdateWorkoutSchedule(workoutSchedule);

            db.UpdateRegenerationIndexes(user.UserID, userSettings.ExerciseSelectionRegenerationCount, userSettings.WorkoutTypeSelectionRegenerationCount);
            AcountManager.UpdateSettings(userSettings);
        }
    }
}
