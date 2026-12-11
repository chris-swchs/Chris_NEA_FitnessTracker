using NEA.Forms;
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
    public static class FirstTimeExerciseHandling
    {
        private static DatabaseManager db;
        public static void SendDatabase(DatabaseManager DB)
        {
            db = DB;
        }
        public static TimedExercise RunAlgorithmForTimed(TimedExercise exercise)
        {
            using (FirstTimeTimedExerciseForm form = new FirstTimeTimedExerciseForm(exercise))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    return form.GetTargets();
                }

                return null;
            }
        }
        public static Set[] RunAlgorithmForRepbased(RepBasedExercise exercise)
        {
            int minReps = ProgressAnalysis.GetUserRepRange().Min;
            int maxReps = ProgressAnalysis.GetUserRepRange().Max;

            int minSets = ProgressAnalysis.GetUserSetRange().Min;
            int maxSets = ProgressAnalysis.GetUserSetRange().Max;

            int averageSets = (int)Math.Round((minSets + maxSets) / 2.0, MidpointRounding.AwayFromZero);

            using (FirstTimeRepBasedExerciseForm form = new FirstTimeRepBasedExerciseForm(exercise, maxReps, minReps, averageSets))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    return form.GetTargets();
                }

                return null;
            }
        }
    }
}
