namespace cw_comp1551
{
    partial class create_question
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
            multiple_choice_btn = new Button();
            open_end_btn = new Button();
            true_false_btn = new Button();
            back_btn = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // multiple_choice_btn
            // 
            multiple_choice_btn.Font = new Font("Segoe UI", 20F);
            multiple_choice_btn.Location = new Point(382, 201);
            multiple_choice_btn.Name = "multiple_choice_btn";
            multiple_choice_btn.Size = new Size(369, 88);
            multiple_choice_btn.TabIndex = 0;
            multiple_choice_btn.Text = "Multiple Choice";
            multiple_choice_btn.UseVisualStyleBackColor = true;
            multiple_choice_btn.Click += multiple_choice_btn_Click;
            // 
            // open_end_btn
            // 
            open_end_btn.Font = new Font("Segoe UI", 20F);
            open_end_btn.Location = new Point(382, 340);
            open_end_btn.Name = "open_end_btn";
            open_end_btn.Size = new Size(369, 88);
            open_end_btn.TabIndex = 1;
            open_end_btn.Text = "Open-ended";
            open_end_btn.UseVisualStyleBackColor = true;
            open_end_btn.Click += open_end_btn_Click;
            // 
            // true_false_btn
            // 
            true_false_btn.Font = new Font("Segoe UI", 20F);
            true_false_btn.Location = new Point(382, 485);
            true_false_btn.Name = "true_false_btn";
            true_false_btn.Size = new Size(369, 88);
            true_false_btn.TabIndex = 2;
            true_false_btn.Text = "True / False";
            true_false_btn.UseVisualStyleBackColor = true;
            true_false_btn.Click += true_false_btn_Click;
            // 
            // back_btn
            // 
            back_btn.Location = new Point(34, 581);
            back_btn.Name = "back_btn";
            back_btn.Size = new Size(150, 46);
            back_btn.TabIndex = 3;
            back_btn.Text = "back";
            back_btn.UseVisualStyleBackColor = true;
            back_btn.Click += back_btn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 30F);
            label1.Location = new Point(11, 33);
            label1.Name = "label1";
            label1.Size = new Size(1124, 106);
            label1.TabIndex = 4;
            label1.Text = "Choose your type of questions";
            // 
            // create_question
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(back_btn);
            Controls.Add(true_false_btn);
            Controls.Add(open_end_btn);
            Controls.Add(multiple_choice_btn);
            Name = "create_question";
            Size = new Size(1135, 649);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button multiple_choice_btn;
        private Button open_end_btn;
        private Button true_false_btn;
        private Button back_btn;
        private Label label1;
    }
}
