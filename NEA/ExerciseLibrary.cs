using NEA.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace NEA
    {
        public static class ExerciseLibrary
        {
            public static void AddExerciseRecords(DatabaseManager db)
            {
                // adding exercise records

                // ExerciseID: 1
                db.AddExerciseRecord("Kneeling Hip Flexor Stretch", ExerciseType.Flexibility, MovementPattern.Lunge, MuscleGroup.Quads, "", true, false);
                // ExerciseID: 2
                db.AddExerciseRecord("Single-Leg Balance", ExerciseType.Balance, MovementPattern.Other, MuscleGroup.Calves, "", true, false);
                // ExerciseID: 3
                db.AddExerciseRecord("Standing Quad Stretch", ExerciseType.Flexibility, MovementPattern.Other, MuscleGroup.Quads, "", true, false);
                // ExerciseID: 4
                db.AddExerciseRecord("Conventional Deadlift", ExerciseType.Strength, MovementPattern.HipHinge, MuscleGroup.Glutes, "", false, false);
                // ExerciseID: 5
                db.AddExerciseRecord("Barbell Bicep Curl", ExerciseType.Strength, MovementPattern.ElbowFlexion, MuscleGroup.Biceps, "", false, false);
                // ExerciseID: 6
                db.AddExerciseRecord("Reverse Dumbbell Fly", ExerciseType.Strength, MovementPattern.HorizontalAbduction, MuscleGroup.RearShoulders, "", false, false);
                // ExerciseID: 7
                db.AddExerciseRecord("Tricep Pushdown", ExerciseType.Strength, MovementPattern.ElbowExtension, MuscleGroup.Triceps, "", false, false);
                // ExerciseID: 8
                db.AddExerciseRecord("Incline Dumbbell Press", ExerciseType.Strength, MovementPattern.HorizontalPush, MuscleGroup.UpperChest, "", false, false);
                // ExerciseID: 9
                db.AddExerciseRecord("Leg Press", ExerciseType.Strength, MovementPattern.Squat, MuscleGroup.Quads, "", false, false);
                // ExerciseID: 10
                db.AddExerciseRecord("Dumbbell Lateral Raise", ExerciseType.Strength, MovementPattern.ShoulderAbduction, MuscleGroup.SideShoulders, "", false, false);
                // ExerciseID: 11
                db.AddExerciseRecord("Outdoor Running", ExerciseType.Cardio, MovementPattern.Running, MuscleGroup.Quads, "", true, true);
                // ExerciseID: 12
                db.AddExerciseRecord("Standing Calf Stretch", ExerciseType.Flexibility, MovementPattern.AnklePlantarFlexion, MuscleGroup.Calves, "", true, false);
                // ExerciseID: 13
                db.AddExerciseRecord("Weighted Lying Leg Raises", ExerciseType.Strength, MovementPattern.CoreFlexion, MuscleGroup.LowerCore, "", false, false);
                // ExerciseID: 14
                db.AddExerciseRecord("Mountain Climbers", ExerciseType.Cardio, MovementPattern.CoreStabilisation, MuscleGroup.LowerCore, "", true, false);
                // ExerciseID: 15
                db.AddExerciseRecord("Seated Hamstring Stretch", ExerciseType.Flexibility, MovementPattern.HipHinge, MuscleGroup.Hamstrings, "", true, false);
                // ExerciseID: 16
                db.AddExerciseRecord("Stationary Cycling", ExerciseType.Cardio, MovementPattern.Cycling, MuscleGroup.Quads, "", true, true);
                // ExerciseID: 17
                db.AddExerciseRecord("Dumbbell Single-Leg Romanian Deadlift", ExerciseType.Balance, MovementPattern.HipHinge, MuscleGroup.Hamstrings, "", false, false);
                // ExerciseID: 18
                db.AddExerciseRecord("Hammer Curl", ExerciseType.Strength, MovementPattern.ElbowFlexion, MuscleGroup.Biceps, "", false, false);
                // ExerciseID: 19
                db.AddExerciseRecord("Treadmil Running", ExerciseType.Cardio, MovementPattern.Running, MuscleGroup.Quads, "", true, true);
                // ExerciseID: 20
                db.AddExerciseRecord("Bird Dog Hold", ExerciseType.Balance, MovementPattern.CoreStabilisation, MuscleGroup.LowerCore, "", true, false);
                // ExerciseID: 21
                db.AddExerciseRecord("Bent-Over Barbell Row", ExerciseType.Strength, MovementPattern.HorizontalPull, MuscleGroup.UpperBack, "", false, false);
                // ExerciseID: 22
                db.AddExerciseRecord("Romanian Deadlift", ExerciseType.Strength, MovementPattern.HipHinge, MuscleGroup.Hamstrings, "", false, false);
                // ExerciseID: 23
                db.AddExerciseRecord("Weighted Crunches", ExerciseType.Strength, MovementPattern.CoreFlexion, MuscleGroup.UpperCore, "", false, false);
                // ExerciseID: 24
                db.AddExerciseRecord("Barbell Bench Press", ExerciseType.Strength, MovementPattern.HorizontalPush, MuscleGroup.LowerChest, "", false, false);
                // ExerciseID: 25
                db.AddExerciseRecord("Rowing Machine", ExerciseType.Cardio, MovementPattern.Rowing, MuscleGroup.UpperBack, "", true, true);
                // ExerciseID: 26
                db.AddExerciseRecord("Hip Abduction Machine", ExerciseType.Strength, MovementPattern.HipAbduction, MuscleGroup.Abductors, "", false, false);
                // ExerciseID: 27
                db.AddExerciseRecord("Hip Adduction Machine", ExerciseType.Strength, MovementPattern.HipAdduction, MuscleGroup.Adductors, "", false, false);
                // ExerciseID: 28
                db.AddExerciseRecord("Barbell Hip Thrust", ExerciseType.Strength, MovementPattern.HipExtension, MuscleGroup.Glutes, "", false, false);
                // ExerciseID: 29
                db.AddExerciseRecord("Dumbbell Wrist Curl", ExerciseType.Strength, MovementPattern.WristFlexion, MuscleGroup.Forearms, "", false, false);
                // ExerciseID: 30
                db.AddExerciseRecord("Plank", ExerciseType.Strength, MovementPattern.CoreStabilisation, MuscleGroup.UpperCore, "", true, false);
                // ExerciseID: 31
                db.AddExerciseRecord("Butterfly Stretch", ExerciseType.Flexibility, MovementPattern.HipAdduction, MuscleGroup.Adductors, "", true, false);
                // ExerciseID: 32
                db.AddExerciseRecord("Outdoor Cycling", ExerciseType.Cardio, MovementPattern.Cycling, MuscleGroup.Quads, "", true, true);
                // ExerciseID: 33
                db.AddExerciseRecord("Lying Leg Curl", ExerciseType.Strength, MovementPattern.Other, MuscleGroup.Hamstrings, "", false, false);
                // ExerciseID: 34
                db.AddExerciseRecord("Lat Pulldown", ExerciseType.Strength, MovementPattern.VerticalPull, MuscleGroup.UpperBack, "", false, false);
                // ExerciseID: 35
                db.AddExerciseRecord("Dumbbell Chest Fly", ExerciseType.Strength, MovementPattern.HorizontalAdduction, MuscleGroup.LowerChest, "", false, false);
                // ExerciseID: 36
                db.AddExerciseRecord("Cable Face Pull", ExerciseType.Strength, MovementPattern.HorizontalAbduction, MuscleGroup.RearShoulders, "", false, false);
                // ExerciseID: 37
                db.AddExerciseRecord("Dumbbell Bench Press", ExerciseType.Strength, MovementPattern.HorizontalPush, MuscleGroup.LowerChest, "", false, false);
                // ExerciseID: 38
                db.AddExerciseRecord("Dumbbell Jump Squats", ExerciseType.Pylometric, MovementPattern.Squat, MuscleGroup.Quads, "", false, false);
                // ExerciseID: 39
                db.AddExerciseRecord("Dumbbell Standing Calf Raise", ExerciseType.Strength, MovementPattern.AnklePlantarFlexion, MuscleGroup.Calves, "", false, false);
                // ExerciseID: 40
                db.AddExerciseRecord("Jumping Jacks", ExerciseType.Cardio, MovementPattern.Other, MuscleGroup.Calves, "", true, false);
                // ExerciseID: 41
                db.AddExerciseRecord("Dumbbell Step-Ups", ExerciseType.Strength, MovementPattern.Lunge, MuscleGroup.Quads, "", false, false);
                // ExerciseID: 42
                db.AddExerciseRecord("Seated Cable Row", ExerciseType.Strength, MovementPattern.HorizontalPull, MuscleGroup.UpperBack, "", false, false);
                // ExerciseID: 43
                db.AddExerciseRecord("Barbell Squat", ExerciseType.Strength, MovementPattern.Squat, MuscleGroup.Quads, "", false, false);
                // ExerciseID: 44
                db.AddExerciseRecord("Barbell Overhead Press", ExerciseType.Strength, MovementPattern.VerticalPush, MuscleGroup.FrontShoulders, "", false, false);
                // ExerciseID: 45
                db.AddExerciseRecord("Leg Extension", ExerciseType.Strength, MovementPattern.Other, MuscleGroup.Quads, "", false, false);
                // ExerciseID: 46
                db.AddExerciseRecord("Close-Grip Lat Pulldown", ExerciseType.Strength, MovementPattern.VerticalPull, MuscleGroup.UpperBack, "", false, false);
                // ExerciseID: 47
                db.AddExerciseRecord("Jump Rope", ExerciseType.Cardio, MovementPattern.Other, MuscleGroup.Calves, "", true, false);
                // ExerciseID: 48
                db.AddExerciseRecord("Overhead Tricep Extenson", ExerciseType.Strength, MovementPattern.ElbowExtension, MuscleGroup.Triceps, "", false, false);
                // ExerciseID: 49
                db.AddExerciseRecord("Goblet Squat", ExerciseType.Strength, MovementPattern.Squat, MuscleGroup.Quads, "", false, false);
                // ExerciseID: 50
                db.AddExerciseRecord("Dumbbell Single-Leg Calf Raise", ExerciseType.Balance, MovementPattern.AnklePlantarFlexion, MuscleGroup.Calves, "", false, false);
                // ExerciseID: 51
                db.AddExerciseRecord("Dumbbell Push Press", ExerciseType.Strength, MovementPattern.VerticalPush, MuscleGroup.FrontShoulders, "", false, false);
                // ExerciseID: 52
                db.AddExerciseRecord("Weighted Russian Twists", ExerciseType.Strength, MovementPattern.CoreRotation, MuscleGroup.Obliques, "", false, false);
                // ExerciseID: 53
                db.AddExerciseRecord("Dumbbell Lunges", ExerciseType.Strength, MovementPattern.Lunge, MuscleGroup.Quads, "", false, false);
                // ExerciseID: 54
                db.AddExerciseRecord("Side Plank", ExerciseType.Strength, MovementPattern.CoreStabilisation, MuscleGroup.Obliques, "", true, false);

                // adding equipment to each exercise - exercise ids are commented above each exercise insertion line so i know which exercise i am referencing

                db.AddEquipmentForExercise(Equipment.Barbell, 4);
                db.AddEquipmentForExercise(Equipment.WeightPlates, 4);

                db.AddEquipmentForExercise(Equipment.Barbell, 5);
                db.AddEquipmentForExercise(Equipment.WeightPlates, 5);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 6);

                db.AddEquipmentForExercise(Equipment.CableMachine, 7);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 8);                  
                db.AddEquipmentForExercise(Equipment.AdjustableBench, 8);

                db.AddEquipmentForExercise(Equipment.LegPressMachine, 9);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 10);

                db.AddEquipmentForExercise(Equipment.AnkleWeights, 13);

                db.AddEquipmentForExercise(Equipment.StationaryBike, 16);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 17);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 18);

                db.AddEquipmentForExercise(Equipment.Treadmill, 19);

                db.AddEquipmentForExercise(Equipment.Barbell, 21);
                db.AddEquipmentForExercise(Equipment.WeightPlates, 21);

                db.AddEquipmentForExercise(Equipment.Barbell, 22);
                db.AddEquipmentForExercise(Equipment.WeightPlates, 22);

                db.AddEquipmentForExercise(Equipment.WeightPlates, 23);

                db.AddEquipmentForExercise(Equipment.Barbell, 24);
                db.AddEquipmentForExercise(Equipment.WeightPlates, 24);
                db.AddEquipmentForExercise(Equipment.AdjustableBench, 24);
                db.AddEquipmentForExercise(Equipment.SquatRack, 24);

                db.AddEquipmentForExercise(Equipment.RowingMachine, 25);

                db.AddEquipmentForExercise(Equipment.HipAbductionMachine, 26);

                db.AddEquipmentForExercise(Equipment.HipAdductionMachine, 27);

                db.AddEquipmentForExercise(Equipment.Barbell, 28);
                db.AddEquipmentForExercise(Equipment.WeightPlates, 28);
                db.AddEquipmentForExercise(Equipment.AdjustableBench, 28);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 29);

                db.AddEquipmentForExercise(Equipment.Bicycle, 32);

                db.AddEquipmentForExercise(Equipment.LyingLegCurlMachine, 33);

                db.AddEquipmentForExercise(Equipment.CableMachine, 34);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 35);
                db.AddEquipmentForExercise(Equipment.AdjustableBench, 35);

                db.AddEquipmentForExercise(Equipment.CableMachine, 36);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 37);
                db.AddEquipmentForExercise(Equipment.AdjustableBench, 37);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 38);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 39);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 41);
                db.AddEquipmentForExercise(Equipment.PlyoBox, 41);

                db.AddEquipmentForExercise(Equipment.CableMachine, 42);

                db.AddEquipmentForExercise(Equipment.Barbell, 43);
                db.AddEquipmentForExercise(Equipment.WeightPlates, 43);
                db.AddEquipmentForExercise(Equipment.SquatRack, 43);

                db.AddEquipmentForExercise(Equipment.Barbell, 44);
                db.AddEquipmentForExercise(Equipment.WeightPlates, 44);

                db.AddEquipmentForExercise(Equipment.LegExtensionMachine, 45);

                db.AddEquipmentForExercise(Equipment.CableMachine, 46);

                db.AddEquipmentForExercise(Equipment.JumpRope, 47);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 48);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 49);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 50);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 51);

                db.AddEquipmentForExercise(Equipment.WeightPlates, 52);

                db.AddEquipmentForExercise(Equipment.Dumbbells, 53);
            }
        }
    }
