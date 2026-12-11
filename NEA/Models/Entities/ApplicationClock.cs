using NEA.Models.Entities;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace NEA.Services
{
    public static class ApplicationClock
    {
        // private variables
        private static DatabaseManager db;
        private static readonly Random random = new Random();

        // giving application  class a database reference
        public static void SendDatabase(DatabaseManager DB)
        {
            db = DB;
        }

        // Advances the simulated date forward by one day
        public static void AdvanceDays(Workout currentWorkout)
        {
            // Rule is that workout should be marked completed after the day passes
            if (currentWorkout != null)
            {
                currentWorkout.MarkAsCompleted();
            }

            SetSimulatedDate(GetCurrentDate().AddDays(1));


            if (GetCurrentDate().DayOfWeek == DayOfWeek.Monday)
            {
                // schedule must be reset
                AcountManager.user.UpdateWorkoutSchedule(null);
                AcountManager.user.Settings.ResetRegenerationCounts();
                db.UpdateRegenerationIndexes(AcountManager.user.UserID, 0, 0);
            }
        }

        // Set simulated date to a date
        public static void SetSimulatedDate(DateTime date)
        {
            db.UpdateSimulatedDate(AcountManager.user.UserID, date.Date);
            AcountManager.user.Settings.SimulatedDate = date.Date;
        }

        // Allows other classes to access the current virtual date
        public static DateTime GetCurrentDate()
        {
            return AcountManager.user.Settings.SimulatedDate.Date;
        }

        // Returns array of all possible days of week
        public static DayOfWeek[] getDaysOfWeek()
        {
            DayOfWeek[] days =
            {
                DayOfWeek.Monday,
                DayOfWeek.Tuesday,
                DayOfWeek.Wednesday,
                DayOfWeek.Thursday,
                DayOfWeek.Friday,
                DayOfWeek.Saturday,
                DayOfWeek.Sunday
            };
            return days;
        }

        // Retrieves the date of a day relative to the current week
        public static DateTime GetDateFromDayOfWeek(DayOfWeek day)
        {
            DateTime today = GetCurrentDate();

            // Find Monday of the current week
            int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
            DateTime monday = today.AddDays(-daysSinceMonday);

            // Calculate date of requested day
            int daysFromMonday = ((int)day + 6) % 7;

            return monday.AddDays(daysFromMonday);
        }
    }
}