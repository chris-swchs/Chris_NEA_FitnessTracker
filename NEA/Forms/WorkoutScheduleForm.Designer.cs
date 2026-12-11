namespace NEA.Forms
{
    partial class WorkoutScheduleForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing & (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Label lblAvailability;
            this.dayLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.btnSundayWorkout = new System.Windows.Forms.Button();
            this.btnSaturdayWorkout = new System.Windows.Forms.Button();
            this.btnFridayWorkout = new System.Windows.Forms.Button();
            this.btnThursdayWorkout = new System.Windows.Forms.Button();
            this.btnWednesdayWorkout = new System.Windows.Forms.Button();
            this.btnTuesdayWorkout = new System.Windows.Forms.Button();
            this.lblSunday = new System.Windows.Forms.Label();
            this.lblSaturday = new System.Windows.Forms.Label();
            this.lblFriday = new System.Windows.Forms.Label();
            this.lblThursday = new System.Windows.Forms.Label();
            this.lblWednesday = new System.Windows.Forms.Label();
            this.lblTuesday = new System.Windows.Forms.Label();
            this.lblMonday = new System.Windows.Forms.Label();
            this.btnMondayWorkout = new System.Windows.Forms.Button();
            this.flowLayoutPanelExercises = new System.Windows.Forms.FlowLayoutPanel();
            this.lblWorkoutDetails = new System.Windows.Forms.Label();
            this.lblTimeController = new System.Windows.Forms.Label();
            this.timeControllerPanel = new System.Windows.Forms.Panel();
            this.lblCurrentDate = new System.Windows.Forms.Label();
            this.btnNextDay = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblRegenerationReason = new System.Windows.Forms.Label();
            this.comboboxRegenerationReason = new System.Windows.Forms.ComboBox();
            this.checkedlistboxAvailability = new System.Windows.Forms.CheckedListBox();
            this.btnGenerateWorkoutSchedule = new System.Windows.Forms.Button();
            this.lblGenerateWorkout = new System.Windows.Forms.Label();
            this.btnSettings = new System.Windows.Forms.Button();
            lblAvailability = new System.Windows.Forms.Label();
            this.dayLayoutPanel.SuspendLayout();
            this.timeControllerPanel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblAvailability
            // 
            lblAvailability.AutoSize = true;
            lblAvailability.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            lblAvailability.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lblAvailability.Location = new System.Drawing.Point(118, 112);
            lblAvailability.Margin = new System.Windows.Forms.Padding(10);
            lblAvailability.Name = "lblAvailability";
            lblAvailability.Size = new System.Drawing.Size(125, 29);
            lblAvailability.TabIndex = 7;
            lblAvailability.Text = "Availibility:";
            lblAvailability.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dayLayoutPanel
            // 
            this.dayLayoutPanel.ColumnCount = 7;
            this.dayLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.dayLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.dayLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.dayLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.dayLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.dayLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.dayLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.dayLayoutPanel.Controls.Add(this.btnSundayWorkout, 6, 1);
            this.dayLayoutPanel.Controls.Add(this.btnSaturdayWorkout, 5, 1);
            this.dayLayoutPanel.Controls.Add(this.btnFridayWorkout, 4, 1);
            this.dayLayoutPanel.Controls.Add(this.btnThursdayWorkout, 3, 1);
            this.dayLayoutPanel.Controls.Add(this.btnWednesdayWorkout, 2, 1);
            this.dayLayoutPanel.Controls.Add(this.btnTuesdayWorkout, 1, 1);
            this.dayLayoutPanel.Controls.Add(this.lblSunday, 6, 0);
            this.dayLayoutPanel.Controls.Add(this.lblSaturday, 5, 0);
            this.dayLayoutPanel.Controls.Add(this.lblFriday, 4, 0);
            this.dayLayoutPanel.Controls.Add(this.lblThursday, 3, 0);
            this.dayLayoutPanel.Controls.Add(this.lblWednesday, 2, 0);
            this.dayLayoutPanel.Controls.Add(this.lblTuesday, 1, 0);
            this.dayLayoutPanel.Controls.Add(this.lblMonday, 0, 0);
            this.dayLayoutPanel.Controls.Add(this.btnMondayWorkout, 0, 1);
            this.dayLayoutPanel.Location = new System.Drawing.Point(12, 12);
            this.dayLayoutPanel.Name = "dayLayoutPanel";
            this.dayLayoutPanel.RowCount = 2;
            this.dayLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.dayLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.dayLayoutPanel.Size = new System.Drawing.Size(838, 144);
            this.dayLayoutPanel.TabIndex = 0;
            // 
            // btnSundayWorkout
            // 
            this.btnSundayWorkout.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.btnSundayWorkout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSundayWorkout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSundayWorkout.Location = new System.Drawing.Point(717, 46);
            this.btnSundayWorkout.Name = "btnSundayWorkout";
            this.btnSundayWorkout.Size = new System.Drawing.Size(118, 95);
            this.btnSundayWorkout.TabIndex = 13;
            this.btnSundayWorkout.UseVisualStyleBackColor = false;
            // 
            // btnSaturdayWorkout
            // 
            this.btnSaturdayWorkout.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.btnSaturdayWorkout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSaturdayWorkout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaturdayWorkout.Location = new System.Drawing.Point(598, 46);
            this.btnSaturdayWorkout.Name = "btnSaturdayWorkout";
            this.btnSaturdayWorkout.Size = new System.Drawing.Size(113, 95);
            this.btnSaturdayWorkout.TabIndex = 12;
            this.btnSaturdayWorkout.UseVisualStyleBackColor = false;
            // 
            // btnFridayWorkout
            // 
            this.btnFridayWorkout.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.btnFridayWorkout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFridayWorkout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFridayWorkout.Location = new System.Drawing.Point(479, 46);
            this.btnFridayWorkout.Name = "btnFridayWorkout";
            this.btnFridayWorkout.Size = new System.Drawing.Size(113, 95);
            this.btnFridayWorkout.TabIndex = 11;
            this.btnFridayWorkout.UseVisualStyleBackColor = false;
            // 
            // btnThursdayWorkout
            // 
            this.btnThursdayWorkout.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.btnThursdayWorkout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThursdayWorkout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThursdayWorkout.Location = new System.Drawing.Point(360, 46);
            this.btnThursdayWorkout.Name = "btnThursdayWorkout";
            this.btnThursdayWorkout.Size = new System.Drawing.Size(113, 95);
            this.btnThursdayWorkout.TabIndex = 10;
            this.btnThursdayWorkout.UseVisualStyleBackColor = false;
            // 
            // btnWednesdayWorkout
            // 
            this.btnWednesdayWorkout.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.btnWednesdayWorkout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnWednesdayWorkout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWednesdayWorkout.Location = new System.Drawing.Point(241, 46);
            this.btnWednesdayWorkout.Name = "btnWednesdayWorkout";
            this.btnWednesdayWorkout.Size = new System.Drawing.Size(113, 95);
            this.btnWednesdayWorkout.TabIndex = 9;
            this.btnWednesdayWorkout.UseVisualStyleBackColor = false;
            // 
            // btnTuesdayWorkout
            // 
            this.btnTuesdayWorkout.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.btnTuesdayWorkout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTuesdayWorkout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTuesdayWorkout.Location = new System.Drawing.Point(122, 46);
            this.btnTuesdayWorkout.Name = "btnTuesdayWorkout";
            this.btnTuesdayWorkout.Size = new System.Drawing.Size(113, 95);
            this.btnTuesdayWorkout.TabIndex = 8;
            this.btnTuesdayWorkout.UseVisualStyleBackColor = false;
            // 
            // lblSunday
            // 
            this.lblSunday.AutoSize = true;
            this.lblSunday.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblSunday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSunday.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSunday.Location = new System.Drawing.Point(724, 10);
            this.lblSunday.Margin = new System.Windows.Forms.Padding(10);
            this.lblSunday.Name = "lblSunday";
            this.lblSunday.Size = new System.Drawing.Size(104, 23);
            this.lblSunday.TabIndex = 6;
            this.lblSunday.Text = "Sunday";
            this.lblSunday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSunday.Click += new System.EventHandler(this.label6_Click);
            // 
            // lblSaturday
            // 
            this.lblSaturday.AutoSize = true;
            this.lblSaturday.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblSaturday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSaturday.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaturday.Location = new System.Drawing.Point(605, 10);
            this.lblSaturday.Margin = new System.Windows.Forms.Padding(10);
            this.lblSaturday.Name = "lblSaturday";
            this.lblSaturday.Size = new System.Drawing.Size(99, 23);
            this.lblSaturday.TabIndex = 5;
            this.lblSaturday.Text = "Saturday";
            this.lblSaturday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFriday
            // 
            this.lblFriday.AutoSize = true;
            this.lblFriday.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblFriday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFriday.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFriday.Location = new System.Drawing.Point(486, 10);
            this.lblFriday.Margin = new System.Windows.Forms.Padding(10);
            this.lblFriday.Name = "lblFriday";
            this.lblFriday.Size = new System.Drawing.Size(99, 23);
            this.lblFriday.TabIndex = 4;
            this.lblFriday.Text = "Friday";
            this.lblFriday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblThursday
            // 
            this.lblThursday.AutoSize = true;
            this.lblThursday.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblThursday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblThursday.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThursday.Location = new System.Drawing.Point(367, 10);
            this.lblThursday.Margin = new System.Windows.Forms.Padding(10);
            this.lblThursday.Name = "lblThursday";
            this.lblThursday.Size = new System.Drawing.Size(99, 23);
            this.lblThursday.TabIndex = 3;
            this.lblThursday.Text = "Thursday";
            this.lblThursday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWednesday
            // 
            this.lblWednesday.AutoSize = true;
            this.lblWednesday.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblWednesday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWednesday.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWednesday.Location = new System.Drawing.Point(248, 10);
            this.lblWednesday.Margin = new System.Windows.Forms.Padding(10);
            this.lblWednesday.Name = "lblWednesday";
            this.lblWednesday.Size = new System.Drawing.Size(99, 23);
            this.lblWednesday.TabIndex = 2;
            this.lblWednesday.Text = "Wednesday";
            this.lblWednesday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTuesday
            // 
            this.lblTuesday.AutoSize = true;
            this.lblTuesday.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblTuesday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTuesday.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTuesday.Location = new System.Drawing.Point(129, 10);
            this.lblTuesday.Margin = new System.Windows.Forms.Padding(10);
            this.lblTuesday.Name = "lblTuesday";
            this.lblTuesday.Size = new System.Drawing.Size(99, 23);
            this.lblTuesday.TabIndex = 1;
            this.lblTuesday.Text = "Tuesday";
            this.lblTuesday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMonday
            // 
            this.lblMonday.AutoSize = true;
            this.lblMonday.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblMonday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMonday.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMonday.Location = new System.Drawing.Point(10, 10);
            this.lblMonday.Margin = new System.Windows.Forms.Padding(10);
            this.lblMonday.Name = "lblMonday";
            this.lblMonday.Size = new System.Drawing.Size(99, 23);
            this.lblMonday.TabIndex = 0;
            this.lblMonday.Text = "Monday";
            this.lblMonday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMondayWorkout
            // 
            this.btnMondayWorkout.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.btnMondayWorkout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMondayWorkout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMondayWorkout.Location = new System.Drawing.Point(3, 46);
            this.btnMondayWorkout.Name = "btnMondayWorkout";
            this.btnMondayWorkout.Size = new System.Drawing.Size(113, 95);
            this.btnMondayWorkout.TabIndex = 7;
            this.btnMondayWorkout.Text = "Rest";
            this.btnMondayWorkout.UseVisualStyleBackColor = false;
            // 
            // flowLayoutPanelExercises
            // 
            this.flowLayoutPanelExercises.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanelExercises.AutoScroll = true;
            this.flowLayoutPanelExercises.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanelExercises.Location = new System.Drawing.Point(12, 239);
            this.flowLayoutPanelExercises.Name = "flowLayoutPanelExercises";
            this.flowLayoutPanelExercises.Padding = new System.Windows.Forms.Padding(5);
            this.flowLayoutPanelExercises.Size = new System.Drawing.Size(371, 609);
            this.flowLayoutPanelExercises.TabIndex = 1;
            this.flowLayoutPanelExercises.WrapContents = false;
            // 
            // lblWorkoutDetails
            // 
            this.lblWorkoutDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWorkoutDetails.AutoSize = true;
            this.lblWorkoutDetails.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblWorkoutDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWorkoutDetails.Location = new System.Drawing.Point(96, 197);
            this.lblWorkoutDetails.Margin = new System.Windows.Forms.Padding(10);
            this.lblWorkoutDetails.Name = "lblWorkoutDetails";
            this.lblWorkoutDetails.Size = new System.Drawing.Size(182, 29);
            this.lblWorkoutDetails.TabIndex = 2;
            this.lblWorkoutDetails.Text = "Today: Workout";
            this.lblWorkoutDetails.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWorkoutDetails.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblTimeController
            // 
            this.lblTimeController.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTimeController.AutoSize = true;
            this.lblTimeController.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblTimeController.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeController.Location = new System.Drawing.Point(534, 200);
            this.lblTimeController.Margin = new System.Windows.Forms.Padding(10);
            this.lblTimeController.Name = "lblTimeController";
            this.lblTimeController.Size = new System.Drawing.Size(182, 29);
            this.lblTimeController.TabIndex = 3;
            this.lblTimeController.Text = "Time controller:";
            this.lblTimeController.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTimeController.Click += new System.EventHandler(this.lblTimeController_Click);
            // 
            // timeControllerPanel
            // 
            this.timeControllerPanel.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.timeControllerPanel.Controls.Add(this.lblCurrentDate);
            this.timeControllerPanel.Controls.Add(this.btnNextDay);
            this.timeControllerPanel.Location = new System.Drawing.Point(438, 239);
            this.timeControllerPanel.Name = "timeControllerPanel";
            this.timeControllerPanel.Size = new System.Drawing.Size(374, 116);
            this.timeControllerPanel.TabIndex = 4;
            // 
            // lblCurrentDate
            // 
            this.lblCurrentDate.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCurrentDate.AutoSize = true;
            this.lblCurrentDate.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblCurrentDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentDate.Location = new System.Drawing.Point(8, 10);
            this.lblCurrentDate.Margin = new System.Windows.Forms.Padding(10);
            this.lblCurrentDate.Name = "lblCurrentDate";
            this.lblCurrentDate.Size = new System.Drawing.Size(151, 29);
            this.lblCurrentDate.TabIndex = 5;
            this.lblCurrentDate.Text = "Current date:";
            this.lblCurrentDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNextDay
            // 
            this.btnNextDay.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextDay.Location = new System.Drawing.Point(13, 44);
            this.btnNextDay.Name = "btnNextDay";
            this.btnNextDay.Size = new System.Drawing.Size(138, 69);
            this.btnNextDay.TabIndex = 1;
            this.btnNextDay.Text = "Next day";
            this.btnNextDay.UseVisualStyleBackColor = true;
            this.btnNextDay.Click += new System.EventHandler(this.btnNextDay_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel1.Controls.Add(this.lblRegenerationReason);
            this.panel1.Controls.Add(this.comboboxRegenerationReason);
            this.panel1.Controls.Add(lblAvailability);
            this.panel1.Controls.Add(this.checkedlistboxAvailability);
            this.panel1.Controls.Add(this.btnGenerateWorkoutSchedule);
            this.panel1.Location = new System.Drawing.Point(438, 420);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(374, 350);
            this.panel1.TabIndex = 5;
            // 
            // lblRegenerationReason
            // 
            this.lblRegenerationReason.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRegenerationReason.AutoSize = true;
            this.lblRegenerationReason.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.lblRegenerationReason.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegenerationReason.Location = new System.Drawing.Point(36, 45);
            this.lblRegenerationReason.Margin = new System.Windows.Forms.Padding(10);
            this.lblRegenerationReason.Name = "lblRegenerationReason";
            this.lblRegenerationReason.Size = new System.Drawing.Size(279, 29);
            this.lblRegenerationReason.TabIndex = 7;
            this.lblRegenerationReason.Text = "Reason for regeneration:";
            this.lblRegenerationReason.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboboxRegenerationReason
            // 
            this.comboboxRegenerationReason.FormattingEnabled = true;
            this.comboboxRegenerationReason.Items.AddRange(new object[] {
            "Exercise selection",
            "Workout type selection",
            "Exercise and workout type selection",
            "Change in availability"});
            this.comboboxRegenerationReason.Location = new System.Drawing.Point(19, 87);
            this.comboboxRegenerationReason.Name = "comboboxRegenerationReason";
            this.comboboxRegenerationReason.Size = new System.Drawing.Size(325, 21);
            this.comboboxRegenerationReason.TabIndex = 35;
            // 
            // checkedlistboxAvailability
            // 
            this.checkedlistboxAvailability.CheckOnClick = true;
            this.checkedlistboxAvailability.ColumnWidth = 150;
            this.checkedlistboxAvailability.FormattingEnabled = true;
            this.checkedlistboxAvailability.IntegralHeight = false;
            this.checkedlistboxAvailability.Location = new System.Drawing.Point(19, 154);
            this.checkedlistboxAvailability.MultiColumn = true;
            this.checkedlistboxAvailability.Name = "checkedlistboxAvailability";
            this.checkedlistboxAvailability.Size = new System.Drawing.Size(325, 94);
            this.checkedlistboxAvailability.TabIndex = 34;
            // 
            // btnGenerateWorkoutSchedule
            // 
            this.btnGenerateWorkoutSchedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateWorkoutSchedule.Location = new System.Drawing.Point(82, 269);
            this.btnGenerateWorkoutSchedule.Name = "btnGenerateWorkoutSchedule";
            this.btnGenerateWorkoutSchedule.Size = new System.Drawing.Size(221, 69);
            this.btnGenerateWorkoutSchedule.TabIndex = 6;
            this.btnGenerateWorkoutSchedule.Text = "Generate workout schedule";
            this.btnGenerateWorkoutSchedule.UseVisualStyleBackColor = true;
            this.btnGenerateWorkoutSchedule.Click += new System.EventHandler(this.btnGenerateWorkoutSchedule_Click);
            // 
            // lblGenerateWorkout
            // 
            this.lblGenerateWorkout.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGenerateWorkout.AutoSize = true;
            this.lblGenerateWorkout.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblGenerateWorkout.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenerateWorkout.Location = new System.Drawing.Point(474, 378);
            this.lblGenerateWorkout.Margin = new System.Windows.Forms.Padding(10);
            this.lblGenerateWorkout.Name = "lblGenerateWorkout";
            this.lblGenerateWorkout.Size = new System.Drawing.Size(308, 29);
            this.lblGenerateWorkout.TabIndex = 6;
            this.lblGenerateWorkout.Text = "Generate workout schedule";
            this.lblGenerateWorkout.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblGenerateWorkout.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettings.Location = new System.Drawing.Point(438, 788);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(374, 69);
            this.btnSettings.TabIndex = 36;
            this.btnSettings.Text = "Settings";
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // WorkoutScheduleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(862, 860);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.lblGenerateWorkout);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.timeControllerPanel);
            this.Controls.Add(this.lblTimeController);
            this.Controls.Add(this.lblWorkoutDetails);
            this.Controls.Add(this.flowLayoutPanelExercises);
            this.Controls.Add(this.dayLayoutPanel);
            this.Name = "WorkoutScheduleForm";
            this.Text = "WorkoutScheduleForm";
            this.dayLayoutPanel.ResumeLayout(false);
            this.dayLayoutPanel.PerformLayout();
            this.timeControllerPanel.ResumeLayout(false);
            this.timeControllerPanel.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel dayLayoutPanel;
        private System.Windows.Forms.Label lblWednesday;
        private System.Windows.Forms.Label lblTuesday;
        private System.Windows.Forms.Label lblMonday;
        private System.Windows.Forms.Label lblSunday;
        private System.Windows.Forms.Label lblSaturday;
        private System.Windows.Forms.Label lblFriday;
        private System.Windows.Forms.Label lblThursday;
        private System.Windows.Forms.Button btnSundayWorkout;
        private System.Windows.Forms.Button btnSaturdayWorkout;
        private System.Windows.Forms.Button btnFridayWorkout;
        private System.Windows.Forms.Button btnThursdayWorkout;
        private System.Windows.Forms.Button btnWednesdayWorkout;
        private System.Windows.Forms.Button btnTuesdayWorkout;
        private System.Windows.Forms.Button btnMondayWorkout;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelExercises;
        private System.Windows.Forms.Label lblWorkoutDetails;
        private System.Windows.Forms.Label lblTimeController;
        private System.Windows.Forms.Panel timeControllerPanel;
        private System.Windows.Forms.Label lblCurrentDate;
        private System.Windows.Forms.Button btnNextDay;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnGenerateWorkoutSchedule;
        private System.Windows.Forms.CheckedListBox checkedlistboxAvailability;
        private System.Windows.Forms.ComboBox comboboxRegenerationReason;
        private System.Windows.Forms.Label lblRegenerationReason;
        private System.Windows.Forms.Label lblGenerateWorkout;
        private System.Windows.Forms.Button btnSettings;
    }
}