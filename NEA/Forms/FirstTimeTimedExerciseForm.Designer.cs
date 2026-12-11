namespace NEA.Forms
{
    partial class FirstTimeTimedExerciseForm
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
            this.btnApply = new System.Windows.Forms.Button();
            this.txtSelectedSpeed = new System.Windows.Forms.TextBox();
            this.lblExerciseDescription = new System.Windows.Forms.TextBox();
            this.lblExerciseName = new System.Windows.Forms.Label();
            this.txtSelectedDuration = new System.Windows.Forms.TextBox();
            this.lblSelectedDuration = new System.Windows.Forms.Label();
            this.lblSelectedSpeed = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnApply.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApply.Location = new System.Drawing.Point(84, 361);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(374, 69);
            this.btnApply.TabIndex = 44;
            this.btnApply.Text = "Apply";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // txtSelectedSpeed
            // 
            this.txtSelectedSpeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSelectedSpeed.Location = new System.Drawing.Point(2, 311);
            this.txtSelectedSpeed.Name = "txtSelectedSpeed";
            this.txtSelectedSpeed.Size = new System.Drawing.Size(544, 26);
            this.txtSelectedSpeed.TabIndex = 43;
            this.txtSelectedSpeed.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblExerciseDescription
            // 
            this.lblExerciseDescription.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblExerciseDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblExerciseDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExerciseDescription.ForeColor = System.Drawing.SystemColors.WindowText;
            this.lblExerciseDescription.Location = new System.Drawing.Point(20, 63);
            this.lblExerciseDescription.Multiline = true;
            this.lblExerciseDescription.Name = "lblExerciseDescription";
            this.lblExerciseDescription.ReadOnly = true;
            this.lblExerciseDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.lblExerciseDescription.Size = new System.Drawing.Size(495, 102);
            this.lblExerciseDescription.TabIndex = 41;
            this.lblExerciseDescription.Text = "Exercise description";
            // 
            // lblExerciseName
            // 
            this.lblExerciseName.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblExerciseName.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExerciseName.Location = new System.Drawing.Point(-8, 21);
            this.lblExerciseName.Name = "lblExerciseName";
            this.lblExerciseName.Size = new System.Drawing.Size(559, 29);
            this.lblExerciseName.TabIndex = 40;
            this.lblExerciseName.Text = "Exercise name";
            this.lblExerciseName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSelectedDuration
            // 
            this.txtSelectedDuration.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSelectedDuration.Location = new System.Drawing.Point(2, 232);
            this.txtSelectedDuration.Name = "txtSelectedDuration";
            this.txtSelectedDuration.Size = new System.Drawing.Size(549, 26);
            this.txtSelectedDuration.TabIndex = 39;
            this.txtSelectedDuration.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblSelectedDuration
            // 
            this.lblSelectedDuration.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblSelectedDuration.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedDuration.Location = new System.Drawing.Point(5, 192);
            this.lblSelectedDuration.Name = "lblSelectedDuration";
            this.lblSelectedDuration.Size = new System.Drawing.Size(546, 25);
            this.lblSelectedDuration.TabIndex = 38;
            this.lblSelectedDuration.Text = "Estimated / current duration (seconds)";
            this.lblSelectedDuration.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSelectedSpeed
            // 
            this.lblSelectedSpeed.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblSelectedSpeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedSpeed.Location = new System.Drawing.Point(-3, 265);
            this.lblSelectedSpeed.Name = "lblSelectedSpeed";
            this.lblSelectedSpeed.Size = new System.Drawing.Size(554, 25);
            this.lblSelectedSpeed.TabIndex = 42;
            this.lblSelectedSpeed.Text = "Estimated / current speed (km/h)";
            this.lblSelectedSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FirstTimeTimedExerciseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(542, 450);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.txtSelectedSpeed);
            this.Controls.Add(this.lblSelectedSpeed);
            this.Controls.Add(this.lblExerciseDescription);
            this.Controls.Add(this.lblExerciseName);
            this.Controls.Add(this.txtSelectedDuration);
            this.Controls.Add(this.lblSelectedDuration);
            this.Name = "FirstTimeTimedExerciseForm";
            this.Text = "FirstTimeTimedExerciseForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.TextBox txtSelectedSpeed;
        private System.Windows.Forms.TextBox lblExerciseDescription;
        private System.Windows.Forms.Label lblExerciseName;
        private System.Windows.Forms.TextBox txtSelectedDuration;
        private System.Windows.Forms.Label lblSelectedDuration;
        private System.Windows.Forms.Label lblSelectedSpeed;
    }
}