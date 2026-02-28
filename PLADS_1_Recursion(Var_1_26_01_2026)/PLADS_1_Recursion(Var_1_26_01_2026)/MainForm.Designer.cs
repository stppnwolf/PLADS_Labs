namespace PLADS_1_Recursion_Var_1_26_01_2026_
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelLabName = new Label();
            buttonAboutProgram = new Button();
            buttonTask = new Button();
            buttonExit = new Button();
            SuspendLayout();
            // 
            // labelLabName
            // 
            labelLabName.Anchor = AnchorStyles.None;
            labelLabName.AutoSize = true;
            labelLabName.Location = new Point(305, 88);
            labelLabName.Name = "labelLabName";
            labelLabName.Size = new Size(185, 20);
            labelLabName.TabIndex = 0;
            labelLabName.Text = "Лабораторная работа #1";
            // 
            // buttonAboutProgram
            // 
            buttonAboutProgram.Anchor = AnchorStyles.None;
            buttonAboutProgram.Location = new Point(338, 136);
            buttonAboutProgram.Name = "buttonAboutProgram";
            buttonAboutProgram.Size = new Size(117, 29);
            buttonAboutProgram.TabIndex = 1;
            buttonAboutProgram.Text = "О программе";
            buttonAboutProgram.UseVisualStyleBackColor = true;
            buttonAboutProgram.MouseClick += buttonAboutProgram_MouseClick;
            // 
            // buttonTask
            // 
            buttonTask.Anchor = AnchorStyles.None;
            buttonTask.Location = new Point(338, 171);
            buttonTask.Name = "buttonTask";
            buttonTask.Size = new Size(117, 29);
            buttonTask.TabIndex = 2;
            buttonTask.Text = "Задание";
            buttonTask.UseVisualStyleBackColor = true;
            // 
            // buttonExit
            // 
            buttonExit.Anchor = AnchorStyles.None;
            buttonExit.Location = new Point(338, 206);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(117, 29);
            buttonExit.TabIndex = 3;
            buttonExit.Text = "Выход";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.MouseClick += buttonExit_MouseClick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(801, 450);
            Controls.Add(buttonExit);
            Controls.Add(buttonTask);
            Controls.Add(buttonAboutProgram);
            Controls.Add(labelLabName);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelLabName;
        private Button buttonAboutProgram;
        private Button buttonTask;
        private Button buttonExit;
    }
}
