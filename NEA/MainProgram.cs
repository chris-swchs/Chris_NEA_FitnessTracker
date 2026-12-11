using NEA.Models.Entities;
using NEA.Models.LinkedLists;
using NEA.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA
{

     class MainProgram
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            DatabaseManager DB = new DatabaseManager();
            DB.InitializeDatabase();

            //ExerciseLibrary.AddExerciseRecords(DB);

            ApplicationClock.SendDatabase(DB);
            AcountManager.SendDatabase(DB);
            ExerciseOrdering.SendDatabase(DB);
            ExerciseSelection.SendDatabase(DB);
            FirstTimeExerciseHandling.SendDatabase(DB);
            ProgressAnalysis.SendDatabase(DB);
            WorkoutScheduleGeneration.SendDatabase(DB);
            WorkoutTypeSelection.SendDatabase(DB);


            Application.Run(new StartupForm());
        }
    }
}
