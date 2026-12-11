namespace NEA.Forms
{
    partial class RepBasedExerciseCard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblExerciseName = new System.Windows.Forms.Label();
            this.completedButton = new System.Windows.Forms.Button();
            this.failedButton = new System.Windows.Forms.Button();
            this.txtExerciseDescription = new System.Windows.Forms.TextBox();
            this.tablelayoutSets = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSetNumber = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblExerciseName
            // 
            this.lblExerciseName.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblExerciseName.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblExerciseName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExerciseName.Location = new System.Drawing.Point(3, 10);
            this.lblExerciseName.Name = "lblExerciseName";
            this.lblExerciseName.Size = new System.Drawing.Size(340, 24);
            this.lblExerciseName.TabIndex = 0;
            this.lblExerciseName.Text = "Exercise name";
            this.lblExerciseName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblExerciseName.Click += new System.EventHandler(this.label1_Click);
            // 
            // completedButton
            // 
            this.completedButton.BackColor = System.Drawing.Color.Green;
            this.completedButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.completedButton.Location = new System.Drawing.Point(3, 290);
            this.completedButton.Name = "completedButton";
            this.completedButton.Size = new System.Drawing.Size(122, 39);
            this.completedButton.TabIndex = 2;
            this.completedButton.Text = "Completed";
            this.completedButton.UseVisualStyleBackColor = false;
            this.completedButton.Click += new System.EventHandler(this.completedButton_Click);
            // 
            // failedButton
            // 
            this.failedButton.BackColor = System.Drawing.Color.IndianRed;
            this.failedButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.failedButton.Location = new System.Drawing.Point(229, 290);
            this.failedButton.Name = "failedButton";
            this.failedButton.Size = new System.Drawing.Size(122, 39);
            this.failedButton.TabIndex = 3;
            this.failedButton.Text = "Failed";
            this.failedButton.UseVisualStyleBackColor = false;
            this.failedButton.Click += new System.EventHandler(this.failedButton_Click);
            // 
            // txtExerciseDescription
            // 
            this.txtExerciseDescription.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.txtExerciseDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtExerciseDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExerciseDescription.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtExerciseDescription.Location = new System.Drawing.Point(3, 46);
            this.txtExerciseDescription.Multiline = true;
            this.txtExerciseDescription.Name = "txtExerciseDescription";
            this.txtExerciseDescription.ReadOnly = true;
            this.txtExerciseDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtExerciseDescription.Size = new System.Drawing.Size(340, 86);
            this.txtExerciseDescription.TabIndex = 4;
            this.txtExerciseDescription.Text = "Exercise description";
            // 
            // tablelayoutSets
            // 
            this.tablelayoutSets.AutoScroll = true;
            this.tablelayoutSets.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.tablelayoutSets.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.tablelayoutSets.Location = new System.Drawing.Point(3, 138);
            this.tablelayoutSets.Name = "tablelayoutSets";
            this.tablelayoutSets.Size = new System.Drawing.Size(340, 108);
            this.tablelayoutSets.TabIndex = 5;
            this.tablelayoutSets.WrapContents = false;
            // 
            // lblSetNumber
            // 
            this.lblSetNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSetNumber.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblSetNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSetNumber.Location = new System.Drawing.Point(102, 263);
            this.lblSetNumber.Name = "lblSetNumber";
            this.lblSetNumber.Size = new System.Drawing.Size(146, 24);
            this.lblSetNumber.TabIndex = 6;
            this.lblSetNumber.Text = "Set: 1";
            this.lblSetNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSetNumber.Click += new System.EventHandler(this.lblSetNumber_Click);
            // 
            // RepBasedExerciseCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.Controls.Add(this.lblSetNumber);
            this.Controls.Add(this.tablelayoutSets);
            this.Controls.Add(this.txtExerciseDescription);
            this.Controls.Add(this.failedButton);
            this.Controls.Add(this.completedButton);
            this.Controls.Add(this.lblExerciseName);
            this.Name = "RepBasedExerciseCard";
            this.Size = new System.Drawing.Size(354, 332);
            this.Load += new System.EventHandler(this.RepBasedExerciseCard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblExerciseName;
        private System.Windows.Forms.Button completedButton;
        private System.Windows.Forms.Button failedButton;
        private System.Windows.Forms.TextBox txtExerciseDescription;
        private System.Windows.Forms.FlowLayoutPanel tablelayoutSets;
        private System.Windows.Forms.Label lblSetNumber;
    }
}
