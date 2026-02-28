namespace PLADS_1_Recursion_Var_1_26_01_2026_
{
    partial class ExitForm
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
            labelAsk = new Label();
            buttonYes = new Button();
            buttonNo = new Button();
            SuspendLayout();
            // 
            // labelAsk
            // 
            labelAsk.Anchor = AnchorStyles.None;
            labelAsk.AutoSize = true;
            labelAsk.Location = new Point(290, 161);
            labelAsk.Name = "labelAsk";
            labelAsk.Size = new Size(226, 20);
            labelAsk.TabIndex = 0;
            labelAsk.Text = "Вы точно хотите хотите выйти?";
            // 
            // buttonYes
            // 
            buttonYes.Anchor = AnchorStyles.None;
            buttonYes.Location = new Point(305, 199);
            buttonYes.Name = "buttonYes";
            buttonYes.Size = new Size(94, 29);
            buttonYes.TabIndex = 1;
            buttonYes.Text = "Да";
            buttonYes.UseVisualStyleBackColor = true;
            buttonYes.MouseClick += buttonYes_MouseClick;
            // 
            // buttonNo
            // 
            buttonNo.Anchor = AnchorStyles.None;
            buttonNo.Location = new Point(405, 199);
            buttonNo.Name = "buttonNo";
            buttonNo.Size = new Size(94, 29);
            buttonNo.TabIndex = 2;
            buttonNo.Text = "Нет";
            buttonNo.UseVisualStyleBackColor = true;
            buttonNo.MouseClick += buttonNo_MouseClick;
            // 
            // ExitForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonNo);
            Controls.Add(buttonYes);
            Controls.Add(labelAsk);
            Name = "ExitForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ExitForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelAsk;
        private Button buttonYes;
        private Button buttonNo;
    }
}