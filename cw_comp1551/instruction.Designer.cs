namespace cw_comp1551
{
    partial class instruction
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            back_btn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 30F);
            label1.Location = new Point(342, 16);
            label1.Name = "label1";
            label1.Size = new Size(420, 106);
            label1.TabIndex = 0;
            label1.Text = "Instruction";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(36, 152);
            label2.Name = "label2";
            label2.Size = new Size(288, 32);
            label2.TabIndex = 1;
            label2.Text = "Create Questions Mode:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(551, 152);
            label3.Name = "label3";
            label3.Size = new Size(142, 32);
            label3.TabIndex = 2;
            label3.Text = "Play Mode:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 210);
            label4.Name = "label4";
            label4.Size = new Size(356, 32);
            label4.TabIndex = 3;
            label4.Text = "Step 1: Choose type of question";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(36, 269);
            label5.Name = "label5";
            label5.Size = new Size(381, 32);
            label5.TabIndex = 4;
            label5.Text = "Step 2: Type question into the box";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(36, 328);
            label6.Name = "label6";
            label6.Size = new Size(296, 32);
            label6.TabIndex = 5;
            label6.Text = "Step 3: Declare the answer";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(36, 387);
            label7.Name = "label7";
            label7.Size = new Size(406, 32);
            label7.TabIndex = 6;
            label7.Text = "Step 4: Click \"Add\" to add a question";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(36, 445);
            label8.Name = "label8";
            label8.Size = new Size(948, 32);
            label8.TabIndex = 7;
            label8.Text = "Step 5 (Optional): Click on a question in question list box then click \"Delete\" to delete it";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(36, 540);
            label9.Name = "label9";
            label9.Size = new Size(501, 32);
            label9.TabIndex = 8;
            label9.Text = "Step 6: Click \"Done\" to finish adding question";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(229, 491);
            label10.Name = "label10";
            label10.Size = new Size(790, 32);
            label10.TabIndex = 9;
            label10.Text = "Click on a question in question list box, edit it then click \"Add\" to update";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(551, 210);
            label11.Name = "label11";
            label11.Size = new Size(312, 32);
            label11.TabIndex = 10;
            label11.Text = "Step 1: Answer the question";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(551, 269);
            label12.Name = "label12";
            label12.Size = new Size(348, 32);
            label12.TabIndex = 11;
            label12.Text = "Step 2: Click \"Next\" to continue";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(630, 328);
            label13.Name = "label13";
            label13.Size = new Size(463, 32);
            label13.TabIndex = 12;
            label13.Text = "Click \"Back\" to get back previous question";
            // 
            // back_btn
            // 
            back_btn.Location = new Point(967, 587);
            back_btn.Name = "back_btn";
            back_btn.Size = new Size(150, 46);
            back_btn.TabIndex = 13;
            back_btn.Text = "back";
            back_btn.UseVisualStyleBackColor = true;
            back_btn.Click += this.back_btn_Click;
            // 
            // instruction
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(back_btn);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "instruction";
            Size = new Size(1135, 649);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Button back_btn;
    }
}
