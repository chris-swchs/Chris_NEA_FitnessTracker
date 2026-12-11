using NEA.Models.Entities;
using NEA.Properties;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Windows.Forms;
using System.Xml.Schema;
using System.Linq;
using static NEA.Services.ApplicationClock;
using System.Runtime.InteropServices;

namespace NEA.Services
{
    public static class ProgressAnalysis
    {
        private static DatabaseManager db;
        private static UserSettings settings;

        private static int userMaxRepCount;
        private static int userMinRepCount;

        private static int userMaxSetCount;
        private static int userMinSetCount;

        private static double volumeWeighting = 0.0;
        private static double peakDemandWeighting = 0.0;

        // constants
        const int totalRepBasedExerciseConfigurations = 7;
        const int totalTimedExerciseConfigurations = 4;
        const int totalTimedIncludingSpeedExerciseConfigurations = 7;
        const double maxPeakDemandChange = 0.05;
        const double maxVolumeChange = 0.10;
        const double historicalPerformanceRecenecyDecay = 0.60;
        //const int historicalPerformanceOccurenceLimit = 100;
        const double MaxDurationIncrease_Duration = 0.2;
        const double MaxDurationIncrease_DurationSpeed = 0.35;
        const double MaxSpeedChange = 0.05;
        const double MaxOverallProgression_Duration = 0.2;
        const double MaxOverallProgression_DurationSpeed = 0.3;
        const int baseRestDuration = 90;

        public static (int Min, int Max) GetUserRepRange()
        {
            return (userMinRepCount, userMaxRepCount);
        }

        public static (int Min, int Max) GetUserSetRange()
        {
            return (userMinSetCount, userMaxSetCount);
        }

        private static (double Min, double Max) GetRepRangeFromGoal(Goal goal)
        {
            switch (goal)
            {
                case Goal.Strength:
                    return (3, 6);

                case Goal.MuscleGrowth:
                    return (8, 12);

                case Goal.CardiovascularFitness:
                    return (12, 20);

                case Goal.GeneralFitness:
                    return (8, 15);

                case Goal.MuscularEndurance:
                    return (12, 20);

                case Goal.Power:
                    return (2, 5);

                case Goal.Mobility:
                    return (8, 15);

                default:
                    throw new ArgumentOutOfRangeException(nameof(goal));
            }
        }

        private static (double Min, double Max) GetSetRangeFromGoal(Goal goal)
        {
            switch (goal)
            {
                case Goal.Strength:
                    return (2, 3);

                case Goal.MuscleGrowth:
                    return (3, 4);

                case Goal.CardiovascularFitness:
                    return (3, 5);

                case Goal.GeneralFitness:
                    return (3, 4);

                case Goal.MuscularEndurance:
                    return (3, 5);

                case Goal.Power:
                    return (3, 5);

                case Goal.Mobility:
                    return (3, 5);

                default:
                    throw new ArgumentOutOfRangeException(nameof(goal));
            }
        }

        private static int GetRequiredNumberOfExerciseOccurences(Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Easy:
                    return 5;
                case Difficulty.Moderate:
                    return 4;
                case Difficulty.Hard:
                    return 3;
                default:
                    throw new ArgumentOutOfRangeException(nameof(difficulty));
            }
        }

        private static double GetDifficultyIncreaseThreshold(Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Easy:
                    return 0.98;
                case Difficulty.Moderate:
                    return 0.92;
                case Difficulty.Hard:
                    return 0.88;
                default:
                    throw new ArgumentOutOfRangeException(nameof(difficulty));
            }
        }
        private static double GetDifficultyDecreaseThreshold(Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Easy:
                    return 0.80;
                case Difficulty.Moderate:
                    return 0.72;
                case Difficulty.Hard:
                    return 0.65;
                default:
                    throw new ArgumentOutOfRangeException(nameof(difficulty));
            }
        }

        private static double GetVolumeWeighting(Goal goal)
        {
            switch (goal)
            {
                case Goal.Strength:
                    return 0.20;

                case Goal.MuscleGrowth:
                    return 0.60;

                case Goal.MuscularEndurance:
                    return 0.80;

                case Goal.GeneralFitness:
                    return 0.50;

                case Goal.Power:
                    return 0.15;

                case Goal.CardiovascularFitness:
                    return 0.85;

                case Goal.Mobility:
                    return 0.70;
                default:
                    throw new ArgumentOutOfRangeException(nameof(goal));
            }
        }

        private static double GetPeakDemandWeighting(Goal goal)
        {
            switch (goal)
            {
                case Goal.Strength:
                    return 0.80;

                case Goal.MuscleGrowth:
                    return 0.40;

                case Goal.MuscularEndurance:
                    return 0.20;

                case Goal.GeneralFitness:
                    return 0.50;

                case Goal.Power:
                    return 0.85;

                case Goal.CardiovascularFitness:
                    return 0.15;

                case Goal.Mobility:
                    return 0.30;

                default:
                    throw new ArgumentOutOfRangeException(nameof(goal));
            }
        }
        private static double GetDesiredProgressChangeFromExperience_RepBased(ExperienceLevel experience)
        {
            switch (experience)
            {
                case ExperienceLevel.Beginner:
                    return 0.015;

                case ExperienceLevel.Intermediate:
                    return 0.0175;

                case ExperienceLevel.Advance:
                    return 0.02;

                default:
                    throw new ArgumentOutOfRangeException(nameof(experience));
            }
        }

        private static double GetDesiredProgressChangeFromDifficulty_RepBased(Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Easy:
                    return 0.005;

                case Difficulty.Moderate:
                    return 0.010;

                case Difficulty.Hard:
                    return 0.015;

                default:
                    throw new ArgumentOutOfRangeException(nameof(difficulty));
            }
        }

        private static double GetDesiredProgressChangeFromExperience_Timed(ExperienceLevel experience)
        {
            switch (experience)
            {
                case ExperienceLevel.Beginner:
                    return 0.04;

                case ExperienceLevel.Intermediate:
                    return 0.05;

                case ExperienceLevel.Advance:
                    return 0.06;

                default:
                    throw new ArgumentOutOfRangeException(nameof(experience));
            }
        }

        private static double GetDesiredProgressChangeFromDifficulty_Timed(Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Easy:
                    return 0.02;

                case Difficulty.Moderate:
                    return 0.04;

                case Difficulty.Hard:
                    return 0.06;

                default:
                    throw new ArgumentOutOfRangeException(nameof(difficulty));
            }
        }

        private static double GetDesiredWeightChangeFromIntensity(Frequency intensity)
        {
            switch (intensity)
            {
                case Frequency.Low:
                    return 0.00;

                case Frequency.Moderate:
                    return 0.015;

                case Frequency.High:
                    return 0.030;

                default:
                    throw new ArgumentOutOfRangeException(nameof(Frequency));
            }
        }

        private static double GetDesiredSpeedChangeFromIntensity(Frequency intensity)
        {
            switch (intensity)
            {
                case Frequency.Low:
                    return 0.00;

                case Frequency.Moderate:
                    return 0.015;

                case Frequency.High:
                    return 0.03;

                default:
                    throw new ArgumentOutOfRangeException(nameof(Frequency));
            }
        }

        private static double GetToleranceFromIntensity(Frequency intensity)
        {
            switch (intensity)
            {
                case Frequency.Low:
                    return 0.040;

                case Frequency.Moderate:
                    return 0.040;

                case Frequency.High:
                    return 0.050;

                default:
                    throw new ArgumentOutOfRangeException(nameof(Frequency));
            }
        }
        private static Set[] CopySets(Set[] original)
        {
            Set[] copy = new Set[original.Length];

            for (int i = 0; i < original.Length; i++)
            {
                copy[i] = new Set(original[i].Weight, original[i].Reps, original[i].RestDuration);
            }

            return copy;
        }

        private static RepBasedExercise CopyRepBasedExercise(RepBasedExercise exercise)
        {
            RepBasedExercise newExercise = new RepBasedExercise(exercise.ExerciseName, exercise.ExerciseDescription,
                exercise.ExerciseType, exercise.MovementPattern, exercise.TargetMuscle, exercise.RestDuration, CopySets(exercise.Sets));

            newExercise.ExerciseID = exercise.ExerciseID;

            return newExercise;
        }

        private static Set[] ApplyExerciseConfiguration_RepBased(Set[] currentTargets, int configurationIndex)
        {
            Set[] newTargets = CopySets(currentTargets);

            //Option 1
            if (configurationIndex == 1)
            {
                foreach (var target in newTargets)
                {
                    target.Weight += 2.5;
                }
                return newTargets;
            }

            //Option 2
            if (configurationIndex == 2)
            {
                foreach (var target in newTargets)
                {
                    target.Weight += 3.75;
                    target.Reps -= 1;
                }
                return newTargets;
            }

            //Option 3
            if (configurationIndex == 3)
            {
                foreach (var target in newTargets)
                {
                    target.Reps += 1;
                }
                return newTargets;
            }

            //Option 4
            if (configurationIndex == 4)
            {
                double startWeight = currentTargets[0].Weight + 5.0;
                int startReps = currentTargets[0].Reps - 2;

                int index = 0;
                foreach (var target in newTargets)
                {
                    target.Weight = startWeight - (index * 2.5);
                    target.Reps = startReps + index;
                    index++;
                }

                return newTargets;
            }

            //Option 5
            if (configurationIndex == 5)
            {
                double startWeight = currentTargets[0].Weight;
                int startReps = currentTargets[0].Reps;

                int index = 0;
                foreach (var target in newTargets)
                {
                    target.Weight = startWeight + (index * 2.5);
                    target.Reps = startReps - index;
                    index++;
                }

                return newTargets;
            }

            //Option 6
            if (configurationIndex == 6)
            {
                int startReps = currentTargets[0].Reps;

                int index = 0;
                foreach (var target in newTargets)
                {
                    target.Weight += 2.5;
                    target.Reps = startReps - index;
                    index++;
                }

                return newTargets;
            }

            //Option 7

            if (configurationIndex == 7)
            {
                Set[] expandedTargets = new Set[currentTargets.Length + 1];

                for (int i = 0; i < currentTargets.Length; i++)
                {
                    expandedTargets[i] = new Set(currentTargets[i].Weight, currentTargets[i].Reps, currentTargets[i].RestDuration);
                }

                expandedTargets[currentTargets.Length] = new Set(currentTargets[0].Weight, currentTargets[0].Reps, currentTargets[0].RestDuration);

                return expandedTargets;
            }
            return null;
        }

        private static TimedExercise ApplyExerciseConfiguration_Timed(TimedExercise exercise, int configurationIndex)
        {
            TimedExercise newExercise = new TimedExercise(exercise.ExerciseName, exercise.ExerciseDescription, exercise.ExerciseType,
                exercise.MovementPattern, exercise.TargetMuscle, exercise.RestDuration, exercise.Speed, exercise.Duration);
            newExercise.ExerciseID = exercise.ExerciseID;

            //Option 1
            if (configurationIndex == 1)
            {
                newExercise.Duration += 5;
            }

            //Option 2
            if (configurationIndex == 2)
            {
                newExercise.Duration += 10;
            }

            //Option 3
            if (configurationIndex == 3)
            {
                newExercise.Duration += 20;
            }

            //Option 4
            if (configurationIndex == 4)
            {
                newExercise.Duration += 50;
            }

            return newExercise;
        }

        private static TimedExercise ApplyExerciseConfiguration_TimedIncludingSpeed(TimedExercise exercise, int configurationIndex)
        {
            TimedExercise newExercise = new TimedExercise(exercise.ExerciseName, exercise.ExerciseDescription, exercise.ExerciseType,
                exercise.MovementPattern, exercise.TargetMuscle, exercise.RestDuration, exercise.Speed, exercise.Duration);
            newExercise.ExerciseID = exercise.ExerciseID;

            //Option 1
            if (configurationIndex == 1)
            {
                newExercise.Duration += 60;
            }

            //Option 2
            if (configurationIndex == 2)
            {
                newExercise.Speed += 0.2;
            }

            //Option 3
            if (configurationIndex == 3)
            {
                newExercise.Duration += 120;
            }

            //Option 4
            if (configurationIndex == 4)
            {
                newExercise.Speed += 0.4;
            }

            //Option 5
            if (configurationIndex == 5)
            {
                newExercise.Duration += 60;
                newExercise.Speed += 0.1;
            }

            //Option 6
            if (configurationIndex == 6)
            {
                newExercise.Duration += 120;
                newExercise.Speed -= 0.2;
            }

            //Option 7
            if (configurationIndex == 7)
            {
                newExercise.Duration -= 60;
                newExercise.Speed += 0.4;
            }

            return newExercise;
        }

        private static Set[] ApplyFallBackConfiguration_RepBased(Set[] currentTargets)
        {
            Set[] newTargets = CopySets(currentTargets);

            foreach (var target in newTargets)
            {
                target.Weight = Math.Max(0, target.Weight - 2.5);
            }

            return newTargets;
        }
        private static TimedExercise ApplyFallBackConfiguration_Timed(TimedExercise exercise)
        {
            TimedExercise newExercise = new TimedExercise(exercise.ExerciseName, exercise.ExerciseDescription, exercise.ExerciseType,
                exercise.MovementPattern, exercise.TargetMuscle, exercise.RestDuration, exercise.Speed, exercise.Duration);
            newExercise.ExerciseID = exercise.ExerciseID;

            newExercise.Duration = Math.Max(5, newExercise.Duration - 20);

            return newExercise;
        }

        private static TimedExercise ApplyFallBackConfiguration_TimedIncludingSpeed(TimedExercise exercise)
        {
            TimedExercise newExercise = new TimedExercise(exercise.ExerciseName, exercise.ExerciseDescription, exercise.ExerciseType,
                exercise.MovementPattern, exercise.TargetMuscle, exercise.RestDuration, exercise.Speed, exercise.Duration);
            newExercise.ExerciseID = exercise.ExerciseID;

            newExercise.Duration = Math.Max(5, newExercise.Duration - 20);
            newExercise.Speed = Math.Max(0.1, newExercise.Speed - 0.2);

            return newExercise;
        }

        static private Func<double, double, double> CalculatePercentageChange =
          (to, from) => (to - from) / from;


        public static void AddaptSettingChanges(UserSettings newSettings)
        {
            settings = newSettings;
            double userPrimaryMinRepCount = GetRepRangeFromGoal(settings.PrimaryGoal).Min;
            double userPrimaryMaxRepCount = GetRepRangeFromGoal(settings.PrimaryGoal).Max;

            double userSecondaryMinRepCount = GetRepRangeFromGoal(settings.SecondaryGoal).Min;
            double userSecondaryMaxRepCount = GetRepRangeFromGoal(settings.SecondaryGoal).Max;

            double userPrimaryMinSetCount = GetSetRangeFromGoal(settings.PrimaryGoal).Min;
            double userPrimaryMaxSetCount = GetSetRangeFromGoal(settings.PrimaryGoal).Max;

            double userSecondaryMinSetCount = GetSetRangeFromGoal(settings.SecondaryGoal).Min;
            double userSecondaryMaxSetCount = GetSetRangeFromGoal(settings.SecondaryGoal).Max;

            Func<double, double, double> CalculateMinCount =
               (primaryGoalMin, secondaryGoalMin) =>
                     (primaryGoalMin * 0.75) + (secondaryGoalMin * 0.25);

            Func<double, double, double> CalculateMaxCount =
              (primaryGoalMax, secondaryGoalMax) =>
                    (primaryGoalMax * 0.75) + (secondaryGoalMax * 0.25);

            userMinRepCount = Convert.ToInt32(CalculateMinCount(userPrimaryMinRepCount, userSecondaryMinRepCount));
            userMaxRepCount = Convert.ToInt32(CalculateMaxCount(userPrimaryMaxRepCount, userSecondaryMaxRepCount));

            userMinSetCount = Convert.ToInt32(CalculateMinCount(userPrimaryMinSetCount, userSecondaryMinSetCount));
            userMaxSetCount = Convert.ToInt32(CalculateMaxCount(userPrimaryMaxSetCount, userSecondaryMaxSetCount));

            volumeWeighting =
                GetVolumeWeighting(settings.PrimaryGoal) * 0.75 +
                GetVolumeWeighting(settings.SecondaryGoal) * 0.25;

            peakDemandWeighting =
                GetPeakDemandWeighting(settings.PrimaryGoal) * 0.75 +
                GetPeakDemandWeighting(settings.SecondaryGoal) * 0.25;
        }

        public static void SendDatabase(DatabaseManager DB)
        {
            db = DB;
        }

        public static void RunAlgorithm(Exercise exercise, User user, UserSettings userSettings)
        {
   

            // NOTE - make sure database only looks up exercises before the current date

            Difficulty difficultyPreference = userSettings.PreferredWorkoutDifficulty;
            bool isRepBasedExercise = exercise is RepBasedExercise;

            // make db function for timed - can probably combine functions
            if (db.GetExerciseOccurrenceCountSinceDifficultyChange(exercise.ExerciseID, user.UserID, !isRepBasedExercise) >= GetRequiredNumberOfExerciseOccurences(difficultyPreference))
            {
                double increaseThreshold = GetDifficultyIncreaseThreshold(difficultyPreference);
                double decreaseThreshold = GetDifficultyDecreaseThreshold(difficultyPreference);
                double completionPercentage = GetCompletionPercentage(user, exercise);

                int currentDifficultyIndex = isRepBasedExercise ? db.GetRepBasedDifficultyIndex(user.UserID, exercise.ExerciseID)
                    : db.GetTimedDifficultyIndex(user.UserID, exercise.ExerciseID);

                if (completionPercentage >= increaseThreshold)
                {
                    Console.Write($"Increasing difficulty for {exercise.ExerciseName}");
                    // increase difficulty

                    Exercise highestScoreExercise = exercise is RepBasedExercise repbasedExerciseCopy ? CopyRepBasedExercise(repbasedExerciseCopy) : exercise;

                    double HighestScore = Double.NegativeInfinity;
                    int highestScoreConfigurationIndex = 0;

                    if (highestScoreExercise is RepBasedExercise highestScoreRepBasedExercise)
                    {
                        Set[] currentTargets = db.GetTargetsForUserSets(user.UserID, exercise.ExerciseID);

                        for (int configurationIndex = 1; configurationIndex <= totalRepBasedExerciseConfigurations; configurationIndex++)
                        {
                            Set[] candidate = ApplyExerciseConfiguration_RepBased(currentTargets, configurationIndex);

                            double score = CalculateRepBasedScore(currentTargets, candidate, user, exercise, configurationIndex);
                            if (score > HighestScore)
                            {
                                highestScoreRepBasedExercise.UpdateSets(candidate);
                                HighestScore = score;
                                highestScoreConfigurationIndex = configurationIndex;
                            }
                        }
                    }
                    else if (highestScoreExercise is TimedExercise highestScoreTimedExercise)
                    {
                        TimedExercise currentTarget = db.GetTargetsForUserTimedExercise(user.UserID, exercise.ExerciseID);

                        bool speedBased = currentTarget.Speed != 0;
                        int maxLoopCount = speedBased ? totalTimedIncludingSpeedExerciseConfigurations : totalTimedExerciseConfigurations;

                        for (int configurationIndex = 1; configurationIndex <= maxLoopCount; configurationIndex++)
                        {
                            TimedExercise candidate = speedBased ? ApplyExerciseConfiguration_TimedIncludingSpeed(currentTarget, configurationIndex)
                                : ApplyExerciseConfiguration_Timed(currentTarget, configurationIndex);

                            double score = CalculateTimedScore(currentTarget, candidate, user, configurationIndex, speedBased);
                            if (score > HighestScore)
                            {
                                highestScoreExercise = candidate;
                                HighestScore = score;
                                highestScoreConfigurationIndex = configurationIndex;
                            }
                        }
                    }

                    if (HighestScore > Double.NegativeInfinity)
                    {  
                        // calculate rest duration
                        if (highestScoreExercise is RepBasedExercise repBasedExercise)
                        {
                            int restDuration = CalculateRestDuration(settings.Age, getAverageReps(repBasedExercise.Sets), 0, settings.PreferredTrainingIntensity);
                            highestScoreExercise.RestDuration = restDuration;

                            foreach (Set set in repBasedExercise.Sets)
                            {
                                set.RestDuration = restDuration;
                            }
                        }
                        else if (highestScoreExercise is TimedExercise timedExercise)
                        {
                            highestScoreExercise.RestDuration = CalculateRestDuration(settings.Age, 0, timedExercise.Duration, settings.PreferredTrainingIntensity);
                        }
                        //apply changes
                        
                        AddTargetsToDatabase(user, highestScoreExercise, currentDifficultyIndex + 1, highestScoreConfigurationIndex);
                    }
                }
                else if (completionPercentage < decreaseThreshold)
                {
                    Console.Write($"Decreasing difficulty for {exercise.ExerciseName}");
                    //decrease difficulty
                    // MAKE ANOTHER CONFIGURATION FOR WHEN NO PAST EXERCISE HISTORY AVAILABLE

                    if (isRepBasedExercise)
                    {
                        RepBasedExercise[] pastPerformances = db.GetPreviousRepBasedExerciseTargets(exercise.ExerciseID, user.UserID);
                        RepBasedExercise idealPerformance = null;
                        Set[] currentTargets = db.GetTargetsForUserSets(user.UserID, exercise.ExerciseID);

                        double idealPerformanceChange = double.NegativeInfinity;

                        foreach (var pastPerformance in pastPerformances)
                        {
                            Set[] targets = pastPerformance.Sets;

                            // TURN INTO FUNCTION
                            double peakDemandChange = CalculatePercentageChange(getPeakSetDemand(targets), getPeakSetDemand(currentTargets));
                            double volumeChange = CalculatePercentageChange(getTotalVolume(targets), getTotalVolume(currentTargets));
                            double weightChange = CalculatePercentageChange(getAverageweight(targets), getAverageweight(currentTargets));
                            double progressChange = CalculateRepBasedProgressChange(volumeChange, peakDemandChange, volumeWeighting, peakDemandWeighting);

                            if (progressChange < 0 & progressChange > idealPerformanceChange)
                            {
                                idealPerformance = pastPerformance;
                                idealPerformanceChange = progressChange;
                            }
                        }
                        // no easier exercise data available / user only just performed exercise for first time - apply fall safe configuration
                        if (idealPerformance == null)
                        {
                            idealPerformance = CopyRepBasedExercise((RepBasedExercise)exercise);
                            idealPerformance.UpdateSets(ApplyFallBackConfiguration_RepBased(currentTargets)); ;
                        }
                        AddTargetsToDatabase(user, idealPerformance, currentDifficultyIndex + 1, 0);
                    }
                    else
                    {
                        TimedExercise[] pastPerformances = db.GetPreviousTimedExerciseTargets(exercise.ExerciseID, user.UserID);
                        TimedExercise currentTarget = db.GetTargetsForUserTimedExercise(user.UserID, exercise.ExerciseID);
                        TimedExercise idealPerformance = null;

                        bool speedBased = currentTarget.Speed != 0.0;
                        double idealPerformanceChange = double.NegativeInfinity;

                        foreach (var pastPerformance in pastPerformances)
                        {
                            double speedChange = speedBased ? CalculatePercentageChange(pastPerformance.Speed, currentTarget.Speed) : 0.0;
                            double durationChange = CalculatePercentageChange(pastPerformance.Duration, currentTarget.Duration);
                            double progressChange = speedBased ? CalculateTimedProgressChange(durationChange, speedChange) : durationChange;

                            if (progressChange < 0 & progressChange > idealPerformanceChange)
                            {
                                idealPerformance = pastPerformance;
                                idealPerformanceChange = progressChange;
                            }
                        }
                        
                        // no easier exercise data available / user only just performed exercise for first time - apply fall safe configuration
                        if (idealPerformance == null)
                        {
                            idealPerformance = currentTarget.Speed == 0.0 ?
                                ApplyFallBackConfiguration_Timed(currentTarget) : ApplyFallBackConfiguration_TimedIncludingSpeed(currentTarget);
                        }

                        AddTargetsToDatabase(user, idealPerformance, currentDifficultyIndex + 1, 0);
                    }
                }

            }
        }

        private static Func<double, double, double> CalculateProgressAlignment =
          (pProgressChange, pDesiredProgressChange) =>
               Math.Max(0.0, 1.0 - (Math.Abs(pProgressChange - pDesiredProgressChange) / pDesiredProgressChange));

        private static Func<double, double, double, double> CalculateCandidateScore = (P, H, I) =>
            (0.40 * P) + (0.20 * H) + (0.40 * I);

        private static Func<double, double, double> CalculateTimedProgressChange =
             (pDurationChange, pSpeedChange) =>
                   0.50 * pDurationChange + 0.50 * pSpeedChange;

        private static Func<double, double, double, double, double> CalculateRepBasedProgressChange =
          (pVolumeChange, pPeakDemandChange, volumeChangeWeighting, peakDemandChangeWeighting) =>
                (pVolumeChange * volumeChangeWeighting) + (pPeakDemandChange * peakDemandChangeWeighting);

        public static double CalculateRepBasedScore(Set[] current, Set[] candidate, User user, Exercise exercise, int configurationIndex)
        {
            //Validaiton
            double RejectReturn = double.NegativeInfinity;

            if (candidate.Length < userMinSetCount || candidate.Length > userMaxSetCount)
            {
                return RejectReturn;
            }

            foreach (Set set in candidate)
            {
                if (set.Reps < userMinRepCount || set.Reps > userMaxRepCount)
                {
                    return RejectReturn;
                }
            }

            double peakDemandChange = CalculatePercentageChange(getPeakSetDemand(candidate), getPeakSetDemand(current));
            double volumeChange = CalculatePercentageChange(getTotalVolume(candidate), getTotalVolume(current));
            double weightChange = CalculatePercentageChange(getAverageweight(candidate), getAverageweight(current));
            double progressChange = CalculateRepBasedProgressChange(volumeChange, peakDemandChange, volumeWeighting, peakDemandWeighting);

            if (progressChange <= 0 || peakDemandChange > maxPeakDemandChange || volumeChange > maxVolumeChange)
            {
                return RejectReturn;
            }

            //Scoring

            Func<double, double, double, double> CalculateIntensitySuitability =
             (pWeightChange, pdesiredWeightChange, tolerance) =>
                   Math.Max(0.0, 1.0 - (Math.Abs(pWeightChange - pdesiredWeightChange) / tolerance));

            Func<double, double, double, double> CalculateCandidateScore = (P, H, I) =>
              (0.40 * P) + (0.20 * H) + (0.40 * I);


            double desiredProgressChange = GetDesiredProgressChangeFromDifficulty_RepBased(settings.PreferredWorkoutDifficulty)
                + GetDesiredProgressChangeFromExperience_RepBased(settings.ExperienceLevel);

            int[] historicalPerformances = db.GetSetFailiureOfExerciseWithConfiguration(exercise.ExerciseID, user.UserID, configurationIndex);
            double historicalPerformanceSuitabilityScore = 0.0;

            int totalExerciseAttempts = historicalPerformances.Length / 2;
            double numerator = 0.0;
            double denominator = 0.0;

            for (int i = 0; i < historicalPerformances.Length; i += 2)
            {
                int attemptedSets = historicalPerformances[i];
                int FailedSets = historicalPerformances[i + 1];
                double decay = Math.Pow(historicalPerformanceRecenecyDecay, totalExerciseAttempts - (i / 2) - 1);

                numerator += ((double)FailedSets / attemptedSets) * decay;
                denominator += decay;
            }

            historicalPerformanceSuitabilityScore = totalExerciseAttempts > 0 ? 1 - (numerator / denominator) : 0.5;

            double IntensitySuitability = CalculateIntensitySuitability(weightChange, GetDesiredWeightChangeFromIntensity(settings.PreferredTrainingIntensity),
                GetToleranceFromIntensity(settings.PreferredTrainingIntensity));

            return CalculateCandidateScore(CalculateProgressAlignment(progressChange, desiredProgressChange), historicalPerformanceSuitabilityScore, IntensitySuitability);
        }


        public static double CalculateTimedScore(TimedExercise current, TimedExercise candidate, User user, int configurationIndex, bool speedBased)
        {
            //Validaiton

            double RejectReturn = double.NegativeInfinity;

            double speedChange = speedBased ? CalculatePercentageChange(candidate.Speed, current.Speed) : 0.0;
            double durationChange = CalculatePercentageChange(candidate.Duration, current.Duration);
            double progressChange = speedBased ? CalculateTimedProgressChange(durationChange, speedChange) : durationChange;

            double maxDurationIncrease = speedBased ? MaxDurationIncrease_DurationSpeed : MaxDurationIncrease_Duration;
            double maxOverallProgression = speedBased ? MaxOverallProgression_DurationSpeed : MaxOverallProgression_Duration;

            if (progressChange <= 0 || durationChange > maxDurationIncrease || progressChange > maxOverallProgression ||
                candidate.Duration <= 0 || (speedBased & candidate.Speed <= 0))
            {
                return RejectReturn;
            }

            if (speedBased & speedChange > MaxSpeedChange)
            {
                return RejectReturn;
            }


            //Scoring

            Func<double, double, double, double> CalculateIntensitySuitability =
             (pSpeedChange, pDesiredSpeedChange, tolerance) =>
                   Math.Max(0.0, 1.0 - (Math.Abs(pSpeedChange - pDesiredSpeedChange) / tolerance));

            double desiredProgressChange = GetDesiredProgressChangeFromDifficulty_Timed(settings.PreferredWorkoutDifficulty)
                + GetDesiredProgressChangeFromExperience_Timed(settings.ExperienceLevel);

            int[] historicalPerformances = db.GetTimedExerciseFailureWithConfiguration(candidate.ExerciseID, user.UserID, configurationIndex);
            double historicalPerformanceSuitabilityScore = 0.0;

            int totalExerciseAttempts = historicalPerformances.Length;
            double numerator = 0.0;
            double denominator = 0.0;

            int accumulatedIndexTotal = 0;
            double accumulatedExerciseCompletions = 0.0;

            for (int i = 0; i < historicalPerformances.Length; i++)
            {
                double decay = Math.Pow(historicalPerformanceRecenecyDecay, totalExerciseAttempts - i);
                accumulatedIndexTotal += i + 1;
                accumulatedExerciseCompletions += historicalPerformances[i];

                numerator += historicalPerformances[i] * decay;
                denominator += decay;
            }

            historicalPerformanceSuitabilityScore = totalExerciseAttempts > 0 ? 1 - (numerator / denominator) : 0.5;

            double IntensitySuitability = speedBased ? CalculateIntensitySuitability(speedChange, GetDesiredSpeedChangeFromIntensity(settings.PreferredTrainingIntensity),
                GetToleranceFromIntensity(settings.PreferredTrainingIntensity)) : 0.5;

            return CalculateCandidateScore(CalculateProgressAlignment(progressChange, desiredProgressChange), historicalPerformanceSuitabilityScore, IntensitySuitability);
        }

        public static double GetCompletionPercentage(User user, Exercise exercise)
        {
            if (exercise is RepBasedExercise)
            {
                int[] occurences = db.GetAttemptedAndCompletedSetsForExercises(exercise.ExerciseID, user.UserID, 6);
                int accumulatedIndexTotal = 0;
                double accumulatedSetCompletionPercentages = 0;

                for (int i = 0; i < occurences.Length; i += 2)
                {
                    double attemptedSets = Convert.ToDouble(occurences[i]);
                    double completedSets = Convert.ToDouble(occurences[i + 1]);

                    if (attemptedSets == 0)
                        continue;

                    int index = (i / 2) + 1;
                    accumulatedIndexTotal += index;
                    accumulatedSetCompletionPercentages += index * (completedSets / attemptedSets);
                }

                if (accumulatedIndexTotal == 0)
                {
                    return 0.0;
                }

                return accumulatedSetCompletionPercentages / accumulatedIndexTotal;
            }
            else
            {
                int[] occurences = db.GetTimedExerciseCompletion(exercise.ExerciseID, user.UserID, 6);

                int accumulatedIndexTotal = 0;
                double accumulatedExerciseCompletions = 0.0;

                for (int i = 0; i < occurences.Length; i++)
                {
                    int index = i + 1;

                    accumulatedIndexTotal += index;
                    accumulatedExerciseCompletions += index * occurences[i];
                }

                if (accumulatedIndexTotal == 0)
                {
                    return 0.0;
                }

                return accumulatedExerciseCompletions /
                       accumulatedIndexTotal;
            }
        }

        public static double getPeakSetDemand(Set[] sets)
        {
            Func<double, double, double> CalculateSetDemand =
                 (weight, reps) =>
                       weight * (1 + (reps / 30));

            double highestSetDemand = Double.NegativeInfinity;
            foreach (Set set in sets)
            {
                double setDemand = CalculateSetDemand(set.Weight == 0 ? 1 : set.Weight, set.Reps);
                highestSetDemand = setDemand > highestSetDemand ? setDemand : highestSetDemand;
            }

            return highestSetDemand;
        }

        public static double getTotalVolume(Set[] sets)
        {
            Func<double, double, double> CalculateSetVolume =
             (weight, reps) =>
                   reps * weight;

            double totalVolume = 0.0;
            foreach (Set set in sets)
            {
                double setVolume = CalculateSetVolume(set.Weight == 0 ? 1 : set.Weight, set.Reps);
                totalVolume += setVolume;
            }

            return totalVolume;
        }

        public static double getAverageweight(Set[] sets)
        {
            double totalWeight = 0.0;
            foreach (Set set in sets)
            {
                totalWeight += set.Weight;
            }

            return totalWeight / sets.Length;
        }

        public static int getAverageReps(Set[] sets)
        {
            int totalReps = 0;
            foreach (Set set in sets)
            {
                totalReps += set.Reps;
            }

            return totalReps / sets.Length;
        }

        public static void AddTargetsToDatabase(User user, Exercise exercise, int difficultyIndex, int configurationIndex)
        {
            if (exercise is RepBasedExercise repBasedExercise)
            {
                db.RemoveUserSetTargets(user.UserID, exercise.ExerciseID);
                foreach (var set in repBasedExercise.Sets)
                {
                    db.AddUserSetTarget(user.UserID, exercise.ExerciseID, set.Reps, set.Weight, set.RestDuration, difficultyIndex, configurationIndex);
                }
            }
            else if (exercise is TimedExercise highestScoreTimedExercise)
            {
                db.UpdateUserTimedTarget(user.UserID, exercise.ExerciseID, highestScoreTimedExercise.Duration, highestScoreTimedExercise.Speed, highestScoreTimedExercise.RestDuration, difficultyIndex, configurationIndex);
            }
        }

        public static int CalculateRestDuration(int age, double averageReps, int exerciseDuration, Frequency intensity)
        {
            int restDuration = baseRestDuration;

            // Age adjustment
            if (age < 18)
                restDuration -= 15;
            else if (age >= 30 & age < 50)
                restDuration += 15;
            else if (age >= 50)
                restDuration += 30;

            // Repetition adjustment
            if (averageReps == 0)
                restDuration += 0;
            else if (averageReps <= 6)
                restDuration += 60;
            else if (averageReps <= 8)
                restDuration += 30;
            else if (averageReps <= 12)
                restDuration += 15;

            // Duration adjustment
            if (exerciseDuration <= 60)
                restDuration += 0;
            else if (exerciseDuration <= (4 * 60))
                restDuration += 15;
            else if (exerciseDuration <= (8 * 60))
                restDuration += 30;
            else if (exerciseDuration <= (12 * 60))
                restDuration += 45;
            else if (exerciseDuration >= (12 * 60))
                restDuration += 60;

            // Intensity adjustment
            switch (intensity)
            {
                case Frequency.Moderate:
                    restDuration -= 30;
                    break;

                case Frequency.High:
                    restDuration -= 60;
                    break;
            }

            return Math.Max(30, restDuration);
        }
    }
}