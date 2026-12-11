using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace NEA
{
    public static class ExerciseSecondaryMuscleDefinitions
    {
        public static readonly Dictionary<int, Dictionary<MuscleGroup, double>>
            SecondaryMuscleGroups = new Dictionary<int, Dictionary<MuscleGroup, double>>
        {
            // 1 - Kneeling Hip Flexor Stretch
            { 1, new Dictionary<MuscleGroup, double>() },

            // 2 - Single-Leg Balance
            { 2, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 0.6 },
                    { MuscleGroup.Quads, 0.4 }
                }
            },

            // 3 - Standing Quad Stretch
            { 3, new Dictionary<MuscleGroup, double>() },

            // 4 - Conventional Deadlift
            { 4, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Quads, 0.30 },
                    { MuscleGroup.Hamstrings, 0.30 },
                    { MuscleGroup.LowerBack, 0.25 },
                    { MuscleGroup.UpperBack, 0.15 }
                }
            },

            // 5 - Barbell Bicep Curl
            { 5, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Forearms, 1.0 }
                }
            },

            // 6 - Reverse Dumbbell Fly
            { 6, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.UpperBack, 1.0 }
                }
            },

            // 7 - Tricep Pushdown
            { 7, new Dictionary<MuscleGroup, double>() },

            // 8 - Incline Dumbbell Press
            { 8, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.LowerChest, 0.20 },
                    { MuscleGroup.FrontShoulders, 0.40 },
                    { MuscleGroup.Triceps, 0.40 }
                }
            },

            // 9 - Leg Press
            { 9, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 0.8 },
                    { MuscleGroup.Adductors, 0.2 }
                }
            },

            // 10 - Dumbbell Lateral Raise
            { 10, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.FrontShoulders, 1.0 }
                }
            },

            // 11 - Outdoor Running
            { 11, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 0.5 },
                    { MuscleGroup.Calves, 0.5 }
                }
            },

            // 12 - Standing Calf Stretch
            { 12, new Dictionary<MuscleGroup, double>() },

            // 13 - Hanging Leg Raises
            { 13, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.UpperCore, 0.7 },
                    { MuscleGroup.Forearms, 0.3 }
                }
            },

            // 14 - Mountain Climbers
            { 14, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Quads, 0.6 },
                    { MuscleGroup.FrontShoulders, 0.4 }
                }
            },

            // 15 - Seated Hamstring Stretch
            { 15, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Calves, 1.0 }
                }
            },

            // 16 - Stationary Cycling
            { 16, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 0.6 },
                    { MuscleGroup.Hamstrings, 0.4 }
                }
            },

            // 17 - Single-Leg Romanian Deadlift
            { 17, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 0.8 },
                    { MuscleGroup.Calves, 0.2 }
                }
            },

            // 18 - Hammer Curl
            { 18, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Forearms, 1.0 }
                }
            },

            // 19 - Treadmill Running
            { 19, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 0.5 },
                    { MuscleGroup.Calves, 0.5 }
                }
            },

            // 20 - Bird Dog Hold
            { 20, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 0.6 },
                    { MuscleGroup.LowerBack, 0.4 }
                }
            },

            // 21 - Bent-Over Barbell Row
            { 21, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Biceps, 0.40 },
                    { MuscleGroup.RearShoulders, 0.35 },
                    { MuscleGroup.LowerBack, 0.25 }
                }
            },

            // 22 - Romanian Deadlift
            { 22, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 0.6 },
                    { MuscleGroup.LowerBack, 0.3 },
                    { MuscleGroup.Forearms, 0.1 }
                }
            },

            // 23 - Crunches
            { 23, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.LowerCore, 1.0 }
                }
            },

            // 24 - Barbell Bench Press
            { 24, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.UpperChest, 0.20 },
                    { MuscleGroup.FrontShoulders, 0.35 },
                    { MuscleGroup.Triceps, 0.45 }
                }
            },

            // 25 - Rowing Machine
            { 25, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Quads, 0.6 },
                    { MuscleGroup.Glutes, 0.4 }
                }
            },

            // 26 - Hip Abduction Machine
            { 26, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 1.0 }
                }
            },

            // 27 - Hip Adduction Machine
            { 27, new Dictionary<MuscleGroup, double>() },

            // 28 - Barbell Hip Thrust
            { 28, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Hamstrings, 0.5 },
                    { MuscleGroup.Adductors, 0.5 }
                }
            },

            // 29 - Dumbbell Wrist Curl
            { 29, new Dictionary<MuscleGroup, double>() },

            // 30 - Plank
            { 30, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.LowerCore, 0.6 },
                    { MuscleGroup.Obliques, 0.4 }
                }
            },

            // 31 - Butterfly Stretch
            { 31, new Dictionary<MuscleGroup, double>() },

            // 32 - Outdoor Cycling
            { 32, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 0.6 },
                    { MuscleGroup.Hamstrings, 0.4 }
                }
            },

            // 33 - Lying Leg Curl
            { 33, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Calves, 1.0 }
                }
            },

            // 34 - Lat Pulldown
            { 34, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Biceps, 0.50 },
                    { MuscleGroup.Forearms, 0.20 },
                    { MuscleGroup.RearShoulders, 0.30 }
                }
            },

            // 35 - Dumbbell Chest Fly
            { 35, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.UpperChest, 0.7 },
                    { MuscleGroup.FrontShoulders, 0.3 }
                }
            },

            // 36 - Cable Face Pull
            { 36, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.UpperBack, 1.0 }
                }
            },

            // 37 - Push-Ups
            { 37, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.UpperChest, 0.20 },
                    { MuscleGroup.FrontShoulders, 0.35 },
                    { MuscleGroup.Triceps, 0.45 }
                }
            },

            // 38 - Jump Squats
            { 38, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 0.50 },
                    { MuscleGroup.Hamstrings, 0.20 },
                    { MuscleGroup.Calves, 0.30 }
                }
            },

            // 39 - Standing Calf Raise
            { 39, new Dictionary<MuscleGroup, double>() },

            // 40 - Jumping Jacks
            { 40, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Quads, 0.5 },
                    { MuscleGroup.SideShoulders, 0.5 }
                }
            },

            // 41 - Box Jumps
            { 41, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 0.50 },
                    { MuscleGroup.Hamstrings, 0.20 },
                    { MuscleGroup.Calves, 0.30 }
                }
            },

            // 42 - Seated Cable Row
            { 42, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Biceps, 0.45 },
                    { MuscleGroup.RearShoulders, 0.35 },
                    { MuscleGroup.Forearms, 0.20 }
                }
            },

            // 43 - Barbell Squat
            { 43, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 0.50 },
                    { MuscleGroup.Hamstrings, 0.20 },
                    { MuscleGroup.LowerCore, 0.15 },
                    { MuscleGroup.LowerBack, 0.15 }
                }
            },

            // 44 - Barbell Overhead Press
            { 44, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.SideShoulders, 0.30 },
                    { MuscleGroup.Triceps, 0.50 },
                    { MuscleGroup.UpperCore, 0.20 }
                }
            },

            // 45 - Leg Extension
            { 45, new Dictionary<MuscleGroup, double>() },

            // 46 - Pull-Ups
            { 46, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Biceps, 0.50 },
                    { MuscleGroup.Forearms, 0.20 },
                    { MuscleGroup.RearShoulders, 0.30 }
                }
            },

            // 47 - Jump Rope
            { 47, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Quads, 0.7 },
                    { MuscleGroup.Forearms, 0.3 }
                }
            },

            // 48 - Overhead Tricep Extension
            { 48, new Dictionary<MuscleGroup, double>() },

            // 49 - Goblet Squat
            { 49, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 0.60 },
                    { MuscleGroup.Hamstrings, 0.20 },
                    { MuscleGroup.Adductors, 0.20 }
                }
            },

            // 50 - Single-Leg Calf Raise
            { 50, new Dictionary<MuscleGroup, double>() },

            // 51 - Explosive Push-Ups
            { 51, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.UpperChest, 0.20 },
                    { MuscleGroup.FrontShoulders, 0.35 },
                    { MuscleGroup.Triceps, 0.45 }
                }
            },

            // 52 - Russian Twists
            { 52, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.UpperCore, 0.5 },
                    { MuscleGroup.LowerCore, 0.5 }
                }
            },

            // 53 - Dumbbell Lunges
            { 53, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.Glutes, 0.55 },
                    { MuscleGroup.Hamstrings, 0.30 },
                    { MuscleGroup.Calves, 0.15 }
                }
            },

            // 54 - Side Plank
            { 54, new Dictionary<MuscleGroup, double>
                {
                    { MuscleGroup.UpperCore, 0.5 },
                    { MuscleGroup.LowerCore, 0.5 }
                }
            }
        };
    }
}