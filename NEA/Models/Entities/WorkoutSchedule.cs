using NEA.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace NEA.Models.Entities
{
    public class WorkoutSchedule
    {
        // Properties of workout schedule class

        private Workout[] Workouts; 
        public DateTime DateCreated { get; private set; }

        // Constructor
        public WorkoutSchedule(Workout[] workouts, DateTime dateCreated)
        {
            Workouts = workouts;
            DateCreated = dateCreated;

        }

        // Gives the workout schedule a reference to the workouts it contains
        public void UpdateWorkouts(Workout[] workouts)
        {
            Workouts = workouts;
        }

        // Getter function for workouts
        public Workout[] GetWorkouts()
        {
            return Workouts;
        }

        // Retreive the latest workout
        public DateTime GetLatestCompletedWorkout()
        {
            DateTime latestDate = DateTime.MinValue;

            // Compares each date to find the latest one - bigger date = later
            foreach (var workout in Workouts)
            {
                if (workout.Date > latestDate & workout.Completed)
                {
                    latestDate = workout.Date;
                }
            }
            return latestDate;
        }

        // Convert array of workouts consisting of workout objects, to workout slot format which can be used by the workout generation algorithms
        public Dictionary<DateTime, WorkoutType> ConvertToWorkoutSlots()
        {
            Dictionary<DateTime, WorkoutType> completedWorkoutSlots = new Dictionary<DateTime, WorkoutType>();

            // converting each workout to timeslot form
            foreach (var workout in Workouts)
            {
                if (workout.Completed)
                {
                    completedWorkoutSlots[workout.Date] = workout.Workout_WorkoutType;
                }
            }

            return completedWorkoutSlots;
        }
    }
}
