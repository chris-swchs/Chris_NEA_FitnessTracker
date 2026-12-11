namespace NEA.Forms
{
    partial class SettingsForm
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
            if (disposing && (components != null))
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
            this.lblHeading = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnDefault = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.settingsTableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblAvaiilableEquipment = new System.Windows.Forms.Label();
            this.comboboxMainMuscleGroupPriority = new System.Windows.Forms.ComboBox();
            this.lblMainMuscleGroupPriority = new System.Windows.Forms.Label();
            this.comboboxCardioPreference = new System.Windows.Forms.ComboBox();
            this.lblCardioPreference = new System.Windows.Forms.Label();
            this.comboboxPreferredWorkoutDifficulty = new System.Windows.Forms.ComboBox();
            this.lblPreferredWorkoutDifficulty = new System.Windows.Forms.Label();
            this.trackbarCompoundIsolationInterpolation = new System.Windows.Forms.TrackBar();
            this.lblCompoundIsolationInterpolation = new System.Windows.Forms.Label();
            this.comboboxPreferredTrainingIntensity = new System.Windows.Forms.ComboBox();
            this.lblPreferredTrainingIntensity = new System.Windows.Forms.Label();
            this.lblMotivationDisciplineInterpolation = new System.Windows.Forms.Label();
            this.lblPreferredTrainingDays = new System.Windows.Forms.Label();
            this.trackbarMotivationDisciplineInterpolation = new System.Windows.Forms.TrackBar();
            this.lblPreferredSessionDuration = new System.Windows.Forms.Label();
            this.lblExperienceLevel = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblSecondaryGoal = new System.Windows.Forms.Label();
            this.comboboxPreferredTrainingDays = new System.Windows.Forms.ComboBox();
            this.comboboxExperiencelevel = new System.Windows.Forms.ComboBox();
            this.txtPreferredSessionDuration = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.comboBoxSecondaryGoal = new System.Windows.Forms.ComboBox();
            this.comboboxPrimaryGoal = new System.Windows.Forms.ComboBox();
            this.lblPrimaryGoal = new System.Windows.Forms.Label();
            this.checkedlistboxAvailableEquipment = new System.Windows.Forms.CheckedListBox();
            this.lblError = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.settingsTableLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackbarCompoundIsolationInterpolation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackbarMotivationDisciplineInterpolation)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.Location = new System.Drawing.Point(277, 41);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(227, 46);
            this.lblHeading.TabIndex = 4;
            this.lblHeading.Text = "SETTINGS";
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F);
            this.btnCancel.Location = new System.Drawing.Point(24, 674);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(241, 76);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnApply
            // 
            this.btnApply.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F);
            this.btnApply.Location = new System.Drawing.Point(285, 674);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(241, 76);
            this.btnApply.TabIndex = 6;
            this.btnApply.Text = "Apply";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnDefault
            // 
            this.btnDefault.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F);
            this.btnDefault.Location = new System.Drawing.Point(544, 674);
            this.btnDefault.Name = "btnDefault";
            this.btnDefault.Size = new System.Drawing.Size(241, 76);
            this.btnDefault.TabIndex = 7;
            this.btnDefault.Text = "Default";
            this.btnDefault.UseVisualStyleBackColor = true;
            this.btnDefault.Click += new System.EventHandler(this.btnDefault_Click);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.settingsTableLayout);
            this.panel1.Location = new System.Drawing.Point(-1, 90);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(789, 526);
            this.panel1.TabIndex = 8;
            // 
            // settingsTableLayout
            // 
            this.settingsTableLayout.AutoSize = true;
            this.settingsTableLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.settingsTableLayout.ColumnCount = 1;
            this.settingsTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.settingsTableLayout.Controls.Add(this.lblAvaiilableEquipment, 0, 24);
            this.settingsTableLayout.Controls.Add(this.comboboxMainMuscleGroupPriority, 0, 23);
            this.settingsTableLayout.Controls.Add(this.lblMainMuscleGroupPriority, 0, 22);
            this.settingsTableLayout.Controls.Add(this.comboboxCardioPreference, 0, 21);
            this.settingsTableLayout.Controls.Add(this.lblCardioPreference, 0, 20);
            this.settingsTableLayout.Controls.Add(this.comboboxPreferredWorkoutDifficulty, 0, 19);
            this.settingsTableLayout.Controls.Add(this.lblPreferredWorkoutDifficulty, 0, 18);
            this.settingsTableLayout.Controls.Add(this.trackbarCompoundIsolationInterpolation, 0, 17);
            this.settingsTableLayout.Controls.Add(this.lblCompoundIsolationInterpolation, 0, 16);
            this.settingsTableLayout.Controls.Add(this.comboboxPreferredTrainingIntensity, 0, 15);
            this.settingsTableLayout.Controls.Add(this.lblPreferredTrainingIntensity, 0, 14);
            this.settingsTableLayout.Controls.Add(this.lblMotivationDisciplineInterpolation, 0, 12);
            this.settingsTableLayout.Controls.Add(this.lblPreferredTrainingDays, 0, 10);
            this.settingsTableLayout.Controls.Add(this.trackbarMotivationDisciplineInterpolation, 0, 13);
            this.settingsTableLayout.Controls.Add(this.lblPreferredSessionDuration, 0, 8);
            this.settingsTableLayout.Controls.Add(this.lblExperienceLevel, 0, 6);
            this.settingsTableLayout.Controls.Add(this.lblAge, 0, 4);
            this.settingsTableLayout.Controls.Add(this.lblSecondaryGoal, 0, 2);
            this.settingsTableLayout.Controls.Add(this.comboboxPreferredTrainingDays, 0, 11);
            this.settingsTableLayout.Controls.Add(this.comboboxExperiencelevel, 0, 7);
            this.settingsTableLayout.Controls.Add(this.txtPreferredSessionDuration, 0, 9);
            this.settingsTableLayout.Controls.Add(this.txtAge, 0, 5);
            this.settingsTableLayout.Controls.Add(this.comboBoxSecondaryGoal, 0, 3);
            this.settingsTableLayout.Controls.Add(this.comboboxPrimaryGoal, 0, 1);
            this.settingsTableLayout.Controls.Add(this.lblPrimaryGoal, 0, 0);
            this.settingsTableLayout.Controls.Add(this.checkedlistboxAvailableEquipment, 0, 25);
            this.settingsTableLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.settingsTableLayout.Location = new System.Drawing.Point(0, 0);
            this.settingsTableLayout.Name = "settingsTableLayout";
            this.settingsTableLayout.Padding = new System.Windows.Forms.Padding(0, 0, 20, 0);
            this.settingsTableLayout.RowCount = 28;
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 39F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.settingsTableLayout.Size = new System.Drawing.Size(772, 1180);
            this.settingsTableLayout.TabIndex = 9;
            this.settingsTableLayout.Paint += new System.Windows.Forms.PaintEventHandler(this.settingsTableLayout_Paint);
            // 
            // lblAvaiilableEquipment
            // 
            this.lblAvaiilableEquipment.AutoSize = true;
            this.lblAvaiilableEquipment.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblAvaiilableEquipment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAvaiilableEquipment.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvaiilableEquipment.Location = new System.Drawing.Point(3, 960);
            this.lblAvaiilableEquipment.Name = "lblAvaiilableEquipment";
            this.lblAvaiilableEquipment.Size = new System.Drawing.Size(746, 40);
            this.lblAvaiilableEquipment.TabIndex = 32;
            this.lblAvaiilableEquipment.Text = "Available equipment:";
            this.lblAvaiilableEquipment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboboxMainMuscleGroupPriority
            // 
            this.comboboxMainMuscleGroupPriority.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboboxMainMuscleGroupPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboboxMainMuscleGroupPriority.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboboxMainMuscleGroupPriority.FormattingEnabled = true;
            this.comboboxMainMuscleGroupPriority.Location = new System.Drawing.Point(3, 923);
            this.comboboxMainMuscleGroupPriority.Name = "comboboxMainMuscleGroupPriority";
            this.comboboxMainMuscleGroupPriority.Size = new System.Drawing.Size(746, 26);
            this.comboboxMainMuscleGroupPriority.TabIndex = 31;
            this.comboboxMainMuscleGroupPriority.SelectedIndexChanged += new System.EventHandler(this.comboboxMainMuscleGroupPriority_SelectedIndexChanged);
            // 
            // lblMainMuscleGroupPriority
            // 
            this.lblMainMuscleGroupPriority.AutoSize = true;
            this.lblMainMuscleGroupPriority.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblMainMuscleGroupPriority.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMainMuscleGroupPriority.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMainMuscleGroupPriority.Location = new System.Drawing.Point(3, 880);
            this.lblMainMuscleGroupPriority.Name = "lblMainMuscleGroupPriority";
            this.lblMainMuscleGroupPriority.Size = new System.Drawing.Size(746, 40);
            this.lblMainMuscleGroupPriority.TabIndex = 30;
            this.lblMainMuscleGroupPriority.Text = "Main muscle group priority:";
            this.lblMainMuscleGroupPriority.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboboxCardioPreference
            // 
            this.comboboxCardioPreference.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboboxCardioPreference.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboboxCardioPreference.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboboxCardioPreference.FormattingEnabled = true;
            this.comboboxCardioPreference.Location = new System.Drawing.Point(3, 843);
            this.comboboxCardioPreference.Name = "comboboxCardioPreference";
            this.comboboxCardioPreference.Size = new System.Drawing.Size(746, 26);
            this.comboboxCardioPreference.TabIndex = 29;
            this.comboboxCardioPreference.SelectedIndexChanged += new System.EventHandler(this.comboboxCardioPreference_SelectedIndexChanged);
            // 
            // lblCardioPreference
            // 
            this.lblCardioPreference.AutoSize = true;
            this.lblCardioPreference.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblCardioPreference.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCardioPreference.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardioPreference.Location = new System.Drawing.Point(3, 800);
            this.lblCardioPreference.Name = "lblCardioPreference";
            this.lblCardioPreference.Size = new System.Drawing.Size(746, 40);
            this.lblCardioPreference.TabIndex = 28;
            this.lblCardioPreference.Text = "Cardio preference:";
            this.lblCardioPreference.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboboxPreferredWorkoutDifficulty
            // 
            this.comboboxPreferredWorkoutDifficulty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboboxPreferredWorkoutDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboboxPreferredWorkoutDifficulty.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboboxPreferredWorkoutDifficulty.FormattingEnabled = true;
            this.comboboxPreferredWorkoutDifficulty.Location = new System.Drawing.Point(3, 763);
            this.comboboxPreferredWorkoutDifficulty.Name = "comboboxPreferredWorkoutDifficulty";
            this.comboboxPreferredWorkoutDifficulty.Size = new System.Drawing.Size(746, 26);
            this.comboboxPreferredWorkoutDifficulty.TabIndex = 27;
            this.comboboxPreferredWorkoutDifficulty.SelectedIndexChanged += new System.EventHandler(this.comboboxPreferredWorkoutDifficulty_SelectedIndexChanged);
            // 
            // lblPreferredWorkoutDifficulty
            // 
            this.lblPreferredWorkoutDifficulty.AutoSize = true;
            this.lblPreferredWorkoutDifficulty.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblPreferredWorkoutDifficulty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPreferredWorkoutDifficulty.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPreferredWorkoutDifficulty.Location = new System.Drawing.Point(3, 720);
            this.lblPreferredWorkoutDifficulty.Name = "lblPreferredWorkoutDifficulty";
            this.lblPreferredWorkoutDifficulty.Size = new System.Drawing.Size(746, 40);
            this.lblPreferredWorkoutDifficulty.TabIndex = 26;
            this.lblPreferredWorkoutDifficulty.Text = "Preferred workout difficulty:";
            this.lblPreferredWorkoutDifficulty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // trackbarCompoundIsolationInterpolation
            // 
            this.trackbarCompoundIsolationInterpolation.Location = new System.Drawing.Point(3, 683);
            this.trackbarCompoundIsolationInterpolation.Maximum = 100;
            this.trackbarCompoundIsolationInterpolation.Name = "trackbarCompoundIsolationInterpolation";
            this.trackbarCompoundIsolationInterpolation.Size = new System.Drawing.Size(746, 34);
            this.trackbarCompoundIsolationInterpolation.TabIndex = 25;
            this.trackbarCompoundIsolationInterpolation.ValueChanged += new System.EventHandler(this.trackbarCompoundIsolationInterpolation_ValueChanged);
            // 
            // lblCompoundIsolationInterpolation
            // 
            this.lblCompoundIsolationInterpolation.AutoSize = true;
            this.lblCompoundIsolationInterpolation.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblCompoundIsolationInterpolation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCompoundIsolationInterpolation.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompoundIsolationInterpolation.Location = new System.Drawing.Point(3, 640);
            this.lblCompoundIsolationInterpolation.Name = "lblCompoundIsolationInterpolation";
            this.lblCompoundIsolationInterpolation.Size = new System.Drawing.Size(746, 40);
            this.lblCompoundIsolationInterpolation.TabIndex = 24;
            this.lblCompoundIsolationInterpolation.Text = "Do you prefer compound (<-) or isolation exercises (->)?";
            this.lblCompoundIsolationInterpolation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboboxPreferredTrainingIntensity
            // 
            this.comboboxPreferredTrainingIntensity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboboxPreferredTrainingIntensity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboboxPreferredTrainingIntensity.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboboxPreferredTrainingIntensity.FormattingEnabled = true;
            this.comboboxPreferredTrainingIntensity.Location = new System.Drawing.Point(3, 603);
            this.comboboxPreferredTrainingIntensity.Name = "comboboxPreferredTrainingIntensity";
            this.comboboxPreferredTrainingIntensity.Size = new System.Drawing.Size(746, 26);
            this.comboboxPreferredTrainingIntensity.TabIndex = 23;
            this.comboboxPreferredTrainingIntensity.SelectedIndexChanged += new System.EventHandler(this.comboboxPreferredTrainingIntensity_SelectedIndexChanged);
            // 
            // lblPreferredTrainingIntensity
            // 
            this.lblPreferredTrainingIntensity.AutoSize = true;
            this.lblPreferredTrainingIntensity.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblPreferredTrainingIntensity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPreferredTrainingIntensity.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPreferredTrainingIntensity.Location = new System.Drawing.Point(3, 560);
            this.lblPreferredTrainingIntensity.Name = "lblPreferredTrainingIntensity";
            this.lblPreferredTrainingIntensity.Size = new System.Drawing.Size(746, 40);
            this.lblPreferredTrainingIntensity.TabIndex = 22;
            this.lblPreferredTrainingIntensity.Text = "Preferred training intensity:";
            this.lblPreferredTrainingIntensity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMotivationDisciplineInterpolation
            // 
            this.lblMotivationDisciplineInterpolation.AutoSize = true;
            this.lblMotivationDisciplineInterpolation.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblMotivationDisciplineInterpolation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMotivationDisciplineInterpolation.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMotivationDisciplineInterpolation.Location = new System.Drawing.Point(3, 480);
            this.lblMotivationDisciplineInterpolation.Name = "lblMotivationDisciplineInterpolation";
            this.lblMotivationDisciplineInterpolation.Size = new System.Drawing.Size(746, 40);
            this.lblMotivationDisciplineInterpolation.TabIndex = 21;
            this.lblMotivationDisciplineInterpolation.Text = "Are you more motivation driven (<-), or discipline driven (->)?";
            this.lblMotivationDisciplineInterpolation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPreferredTrainingDays
            // 
            this.lblPreferredTrainingDays.AutoSize = true;
            this.lblPreferredTrainingDays.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblPreferredTrainingDays.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPreferredTrainingDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPreferredTrainingDays.Location = new System.Drawing.Point(3, 400);
            this.lblPreferredTrainingDays.Name = "lblPreferredTrainingDays";
            this.lblPreferredTrainingDays.Size = new System.Drawing.Size(746, 40);
            this.lblPreferredTrainingDays.TabIndex = 20;
            this.lblPreferredTrainingDays.Text = "Preferred number of training days per week:";
            this.lblPreferredTrainingDays.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // trackbarMotivationDisciplineInterpolation
            // 
            this.trackbarMotivationDisciplineInterpolation.Location = new System.Drawing.Point(3, 523);
            this.trackbarMotivationDisciplineInterpolation.Maximum = 100;
            this.trackbarMotivationDisciplineInterpolation.Name = "trackbarMotivationDisciplineInterpolation";
            this.trackbarMotivationDisciplineInterpolation.Size = new System.Drawing.Size(746, 34);
            this.trackbarMotivationDisciplineInterpolation.TabIndex = 19;
            this.trackbarMotivationDisciplineInterpolation.ValueChanged += new System.EventHandler(this.trackbarMotivationDisciplineInterpolation_ValueChanged);
            // 
            // lblPreferredSessionDuration
            // 
            this.lblPreferredSessionDuration.AutoSize = true;
            this.lblPreferredSessionDuration.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblPreferredSessionDuration.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPreferredSessionDuration.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPreferredSessionDuration.Location = new System.Drawing.Point(3, 319);
            this.lblPreferredSessionDuration.Name = "lblPreferredSessionDuration";
            this.lblPreferredSessionDuration.Size = new System.Drawing.Size(746, 41);
            this.lblPreferredSessionDuration.TabIndex = 18;
            this.lblPreferredSessionDuration.Text = "Preferred session duration (15-120 minutes):";
            this.lblPreferredSessionDuration.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblExperienceLevel
            // 
            this.lblExperienceLevel.AutoSize = true;
            this.lblExperienceLevel.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblExperienceLevel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExperienceLevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExperienceLevel.Location = new System.Drawing.Point(3, 240);
            this.lblExperienceLevel.Name = "lblExperienceLevel";
            this.lblExperienceLevel.Size = new System.Drawing.Size(746, 40);
            this.lblExperienceLevel.TabIndex = 17;
            this.lblExperienceLevel.Text = "Experience level:";
            this.lblExperienceLevel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblAge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAge.Location = new System.Drawing.Point(3, 160);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(746, 40);
            this.lblAge.TabIndex = 16;
            this.lblAge.Text = "Age (1-99)";
            this.lblAge.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSecondaryGoal
            // 
            this.lblSecondaryGoal.AutoSize = true;
            this.lblSecondaryGoal.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblSecondaryGoal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSecondaryGoal.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSecondaryGoal.Location = new System.Drawing.Point(3, 80);
            this.lblSecondaryGoal.Name = "lblSecondaryGoal";
            this.lblSecondaryGoal.Size = new System.Drawing.Size(746, 40);
            this.lblSecondaryGoal.TabIndex = 15;
            this.lblSecondaryGoal.Text = "Secondary goal:";
            this.lblSecondaryGoal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboboxPreferredTrainingDays
            // 
            this.comboboxPreferredTrainingDays.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboboxPreferredTrainingDays.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboboxPreferredTrainingDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboboxPreferredTrainingDays.FormattingEnabled = true;
            this.comboboxPreferredTrainingDays.Location = new System.Drawing.Point(3, 443);
            this.comboboxPreferredTrainingDays.Name = "comboboxPreferredTrainingDays";
            this.comboboxPreferredTrainingDays.Size = new System.Drawing.Size(746, 26);
            this.comboboxPreferredTrainingDays.TabIndex = 11;
            this.comboboxPreferredTrainingDays.SelectedIndexChanged += new System.EventHandler(this.comboboxPreferredTrainingDays_SelectedIndexChanged);
            // 
            // comboboxExperiencelevel
            // 
            this.comboboxExperiencelevel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboboxExperiencelevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboboxExperiencelevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboboxExperiencelevel.FormattingEnabled = true;
            this.comboboxExperiencelevel.Location = new System.Drawing.Point(3, 283);
            this.comboboxExperiencelevel.Name = "comboboxExperiencelevel";
            this.comboboxExperiencelevel.Size = new System.Drawing.Size(746, 26);
            this.comboboxExperiencelevel.TabIndex = 9;
            this.comboboxExperiencelevel.SelectedIndexChanged += new System.EventHandler(this.comboboxExperiencelevel_SelectedIndexChanged);
            // 
            // txtPreferredSessionDuration
            // 
            this.txtPreferredSessionDuration.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPreferredSessionDuration.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.txtPreferredSessionDuration.Location = new System.Drawing.Point(3, 363);
            this.txtPreferredSessionDuration.Name = "txtPreferredSessionDuration";
            this.txtPreferredSessionDuration.Size = new System.Drawing.Size(746, 26);
            this.txtPreferredSessionDuration.TabIndex = 7;
            this.txtPreferredSessionDuration.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPreferredSessionDuration.TextChanged += new System.EventHandler(this.txtPreferredSessionDuration_TextChanged);
            // 
            // txtAge
            // 
            this.txtAge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.txtAge.Location = new System.Drawing.Point(3, 203);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(746, 26);
            this.txtAge.TabIndex = 5;
            this.txtAge.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAge.TextChanged += new System.EventHandler(this.txtAge_TextChanged);
            // 
            // comboBoxSecondaryGoal
            // 
            this.comboBoxSecondaryGoal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxSecondaryGoal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSecondaryGoal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxSecondaryGoal.FormattingEnabled = true;
            this.comboBoxSecondaryGoal.Location = new System.Drawing.Point(3, 123);
            this.comboBoxSecondaryGoal.Name = "comboBoxSecondaryGoal";
            this.comboBoxSecondaryGoal.Size = new System.Drawing.Size(746, 26);
            this.comboBoxSecondaryGoal.TabIndex = 3;
            this.comboBoxSecondaryGoal.SelectedIndexChanged += new System.EventHandler(this.comboBoxSecondaryGoal_SelectedIndexChanged);
            // 
            // comboboxPrimaryGoal
            // 
            this.comboboxPrimaryGoal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboboxPrimaryGoal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboboxPrimaryGoal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboboxPrimaryGoal.FormattingEnabled = true;
            this.comboboxPrimaryGoal.Location = new System.Drawing.Point(3, 43);
            this.comboboxPrimaryGoal.Name = "comboboxPrimaryGoal";
            this.comboboxPrimaryGoal.Size = new System.Drawing.Size(746, 26);
            this.comboboxPrimaryGoal.TabIndex = 0;
            this.comboboxPrimaryGoal.SelectedIndexChanged += new System.EventHandler(this.comboboxPrimaryGoal_SelectedIndexChanged);
            // 
            // lblPrimaryGoal
            // 
            this.lblPrimaryGoal.AutoSize = true;
            this.lblPrimaryGoal.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblPrimaryGoal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPrimaryGoal.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrimaryGoal.Location = new System.Drawing.Point(3, 0);
            this.lblPrimaryGoal.Name = "lblPrimaryGoal";
            this.lblPrimaryGoal.Size = new System.Drawing.Size(746, 40);
            this.lblPrimaryGoal.TabIndex = 14;
            this.lblPrimaryGoal.Text = "Primary goal:";
            this.lblPrimaryGoal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkedlistboxAvailableEquipment
            // 
            this.checkedlistboxAvailableEquipment.CheckOnClick = true;
            this.checkedlistboxAvailableEquipment.ColumnWidth = 150;
            this.checkedlistboxAvailableEquipment.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkedlistboxAvailableEquipment.FormattingEnabled = true;
            this.checkedlistboxAvailableEquipment.HorizontalScrollbar = true;
            this.checkedlistboxAvailableEquipment.IntegralHeight = false;
            this.checkedlistboxAvailableEquipment.Location = new System.Drawing.Point(3, 1003);
            this.checkedlistboxAvailableEquipment.MultiColumn = true;
            this.checkedlistboxAvailableEquipment.Name = "checkedlistboxAvailableEquipment";
            this.checkedlistboxAvailableEquipment.ScrollAlwaysVisible = true;
            this.checkedlistboxAvailableEquipment.Size = new System.Drawing.Size(746, 94);
            this.checkedlistboxAvailableEquipment.TabIndex = 33;
            this.checkedlistboxAvailableEquipment.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.checkedlistboxAvailableEquipment_ItemCheck);
            // 
            // lblError
            // 
            this.lblError.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblError.AutoSize = true;
            this.lblError.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.25F);
            this.lblError.ForeColor = System.Drawing.Color.Crimson;
            this.lblError.Location = new System.Drawing.Point(280, 633);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(214, 26);
            this.lblError.TabIndex = 9;
            this.lblError.Text = "An error has occured";
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 749);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnDefault);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblHeading);
            this.Name = "SettingsForm";
            this.Text = "SettingsForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.settingsTableLayout.ResumeLayout(false);
            this.settingsTableLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackbarCompoundIsolationInterpolation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackbarMotivationDisciplineInterpolation)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnDefault;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel settingsTableLayout;
        private System.Windows.Forms.ComboBox comboboxPreferredTrainingDays;
        private System.Windows.Forms.ComboBox comboboxExperiencelevel;
        private System.Windows.Forms.TextBox txtPreferredSessionDuration;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.ComboBox comboBoxSecondaryGoal;
        private System.Windows.Forms.ComboBox comboboxPrimaryGoal;
        private System.Windows.Forms.Label lblPrimaryGoal;
        private System.Windows.Forms.Label lblSecondaryGoal;
        private System.Windows.Forms.Label lblPreferredSessionDuration;
        private System.Windows.Forms.Label lblExperienceLevel;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblMotivationDisciplineInterpolation;
        private System.Windows.Forms.Label lblPreferredTrainingDays;
        private System.Windows.Forms.TrackBar trackbarMotivationDisciplineInterpolation;
        private System.Windows.Forms.ComboBox comboboxPreferredTrainingIntensity;
        private System.Windows.Forms.Label lblPreferredTrainingIntensity;
        private System.Windows.Forms.Label lblCompoundIsolationInterpolation;
        private System.Windows.Forms.Label lblPreferredWorkoutDifficulty;
        private System.Windows.Forms.TrackBar trackbarCompoundIsolationInterpolation;
        private System.Windows.Forms.ComboBox comboboxPreferredWorkoutDifficulty;
        private System.Windows.Forms.ComboBox comboboxCardioPreference;
        private System.Windows.Forms.Label lblCardioPreference;
        private System.Windows.Forms.ComboBox comboboxMainMuscleGroupPriority;
        private System.Windows.Forms.Label lblMainMuscleGroupPriority;
        private System.Windows.Forms.Label lblAvaiilableEquipment;
        private System.Windows.Forms.CheckedListBox checkedlistboxAvailableEquipment;
        private System.Windows.Forms.Label lblError;
    }
}