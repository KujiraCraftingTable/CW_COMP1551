namespace cw_comp1551
{
    partial class main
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
            label1 = new Label();
            create_btn = new Button();
            play_btn = new Button();
            label2 = new Label();
            panelContainer = new Panel();
            instruction_btn = new Button();
            label3 = new Label();
            panelContainer.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            // 
            // create_btn
            // 
            create_btn.Location = new Point(443, 370);
            create_btn.Name = "create_btn";
            create_btn.Size = new Size(207, 49);
            create_btn.TabIndex = 3;
            create_btn.Text = "Create Questions";
            create_btn.UseVisualStyleBackColor = true;
            create_btn.Click += create_btn_Click_1;
            // 
            // play_btn
            // 
            play_btn.Location = new Point(443, 470);
            play_btn.Name = "play_btn";
            play_btn.Size = new Size(207, 49);
            play_btn.TabIndex = 4;
            play_btn.Text = "Play Now";
            play_btn.UseVisualStyleBackColor = true;
            play_btn.Click += play_btn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 40F);
            label2.Location = new Point(243, 43);
            label2.Name = "label2";
            label2.Size = new Size(626, 142);
            label2.TabIndex = 1;
            label2.Text = "Welcome to";
            // 
            // panelContainer
            // 
            panelContainer.Controls.Add(label3);
            panelContainer.Controls.Add(instruction_btn);
            panelContainer.Controls.Add(label2);
            panelContainer.Controls.Add(play_btn);
            panelContainer.Controls.Add(create_btn);
            panelContainer.Location = new Point(0, 0);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(1135, 649);
            panelContainer.TabIndex = 2;
            // 
            // instruction_btn
            // 
            instruction_btn.Location = new Point(963, 591);
            instruction_btn.Name = "instruction_btn";
            instruction_btn.Size = new Size(150, 46);
            instruction_btn.TabIndex = 5;
            instruction_btn.Text = "Instruction";
            instruction_btn.UseVisualStyleBackColor = true;
            instruction_btn.Click += instruction_btn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 40F);
            label3.Location = new Point(111, 185);
            label3.Name = "label3";
            label3.Size = new Size(889, 142);
            label3.TabIndex = 6;
            label3.Text = "Question Yourself";
            // 
            // main
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1135, 649);
            Controls.Add(panelContainer);
            Controls.Add(label1);
            Name = "main";
            Text = "QuestionYourSelf";
            panelContainer.ResumeLayout(false);
            panelContainer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private Button create_btn;
        private Button play_btn;
        private Label label2;
        private Panel panelContainer;
        private Button instruction_btn;
        private Label label3;
    }
}
