namespace NEA.Forms
{
    partial class FirstTimeRepBasedExerciseForm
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
            this.lblSelectedWeight = new System.Windows.Forms.Label();
            this.txtSelectedWeight = new System.Windows.Forms.TextBox();
            this.lblExerciseName = new System.Windows.Forms.Label();
            this.lblExerciseDescription = new System.Windows.Forms.TextBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.lblSelectedReps = new System.Windows.Forms.Label();
            this.txtSelectedReps = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblSelectedWeight
            // 
            this.lblSelectedWeight.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblSelectedWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedWeight.Location = new System.Drawing.Point(2, 180);
            this.lblSelectedWeight.Name = "lblSelectedWeight";
            this.lblSelectedWeight.Size = new System.Drawing.Size(546, 25);
            this.lblSelectedWeight.TabIndex = 19;
            this.lblSelectedWeight.Text = "Estimated / current weight (kg)";
            this.lblSelectedWeight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSelectedWeight
            // 
            this.txtSelectedWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSelectedWeight.Location = new System.Drawing.Point(-1, 220);
            this.txtSelectedWeight.Name = "txtSelectedWeight";
            this.txtSelectedWeight.Size = new System.Drawing.Size(549, 26);
            this.txtSelectedWeight.TabIndex = 20;
            this.txtSelectedWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblExerciseName
            // 
            this.lblExerciseName.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblExerciseName.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExerciseName.Location = new System.Drawing.Point(-11, 9);
            this.lblExerciseName.Name = "lblExerciseName";
            this.lblExerciseName.Size = new System.Drawing.Size(559, 29);
            this.lblExerciseName.TabIndex = 21;
            this.lblExerciseName.Text = "Exercise name";
            this.lblExerciseName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblExerciseDescription
            // 
            this.lblExerciseDescription.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblExerciseDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblExerciseDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExerciseDescription.ForeColor = System.Drawing.SystemColors.WindowText;
            this.lblExerciseDescription.Location = new System.Drawing.Point(17, 51);
            this.lblExerciseDescription.Multiline = true;
            this.lblExerciseDescription.Name = "lblExerciseDescription";
            this.lblExerciseDescription.ReadOnly = true;
            this.lblExerciseDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.lblExerciseDescription.Size = new System.Drawing.Size(495, 102);
            this.lblExerciseDescription.TabIndex = 22;
            this.lblExerciseDescription.Text = "Exercise description";
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnApply.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApply.Location = new System.Drawing.Point(81, 349);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(374, 69);
            this.btnApply.TabIndex = 37;
            this.btnApply.Text = "Apply";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // lblSelectedReps
            // 
            this.lblSelectedReps.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblSelectedReps.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedReps.Location = new System.Drawing.Point(-6, 252);
            this.lblSelectedReps.Name = "lblSelectedReps";
            this.lblSelectedReps.Size = new System.Drawing.Size(554, 25);
            this.lblSelectedReps.TabIndex = 23;
            this.lblSelectedReps.Text = "Estimated / current reps";
            this.lblSelectedReps.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSelectedReps
            // 
            this.txtSelectedReps.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSelectedReps.Location = new System.Drawing.Point(-1, 299);
            this.txtSelectedReps.Name = "txtSelectedReps";
            this.txtSelectedReps.Size = new System.Drawing.Size(544, 26);
            this.txtSelectedReps.TabIndex = 24;
            this.txtSelectedReps.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // FirstTimeRepBasedExerciseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(542, 450);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.txtSelectedReps);
            this.Controls.Add(this.lblSelectedReps);
            this.Controls.Add(this.lblExerciseDescription);
            this.Controls.Add(this.lblExerciseName);
            this.Controls.Add(this.txtSelectedWeight);
            this.Controls.Add(this.lblSelectedWeight);
            this.Name = "FirstTimeRepBasedExerciseForm";
            this.Text = "FirstTimeRepBasedExerciseForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSelectedWeight;
        private System.Windows.Forms.TextBox txtSelectedWeight;
        private System.Windows.Forms.Label lblExerciseName;
        private System.Windows.Forms.TextBox lblExerciseDescription;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Label lblSelectedReps;
        private System.Windows.Forms.TextBox txtSelectedReps;
    }
}