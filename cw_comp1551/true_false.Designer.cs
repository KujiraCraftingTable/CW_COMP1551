namespace cw_comp1551
{
    partial class true_false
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
            back_btn = new Button();
            label1 = new Label();
            question_input = new RichTextBox();
            add_btn = new Button();
            done_btn = new Button();
            question_list = new ListBox();
            select_true_btn = new Button();
            select_false_btn = new Button();
            delete_btn = new Button();
            label3 = new Label();
            label2 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // back_btn
            // 
            back_btn.Location = new Point(23, 22);
            back_btn.Name = "back_btn";
            back_btn.Size = new Size(43, 43);
            back_btn.TabIndex = 13;
            back_btn.Text = "<";
            back_btn.UseVisualStyleBackColor = true;
            back_btn.Click += back_btn_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F);
            label1.Location = new Point(424, 22);
            label1.Name = "label1";
            label1.Size = new Size(265, 65);
            label1.TabIndex = 12;
            label1.Text = "True / False";
            // 
            // question_input
            // 
            question_input.Location = new Point(47, 115);
            question_input.Name = "question_input";
            question_input.Size = new Size(1031, 253);
            question_input.TabIndex = 14;
            question_input.Text = "";
            // 
            // add_btn
            // 
            add_btn.Location = new Point(535, 564);
            add_btn.Name = "add_btn";
            add_btn.Size = new Size(150, 46);
            add_btn.TabIndex = 17;
            add_btn.Text = "Add";
            add_btn.UseVisualStyleBackColor = true;
            add_btn.Click += add_btn_Click_1;
            // 
            // done_btn
            // 
            done_btn.Location = new Point(928, 564);
            done_btn.Name = "done_btn";
            done_btn.Size = new Size(150, 46);
            done_btn.TabIndex = 16;
            done_btn.Text = "Done";
            done_btn.UseVisualStyleBackColor = true;
            done_btn.Click += done_btn_Click_2;
            // 
            // question_list
            // 
            question_list.FormattingEnabled = true;
            question_list.Location = new Point(535, 415);
            question_list.Name = "question_list";
            question_list.Size = new Size(543, 132);
            question_list.TabIndex = 15;
            question_list.SelectedIndexChanged += question_list_SelectedIndexChanged;
            // 
            // select_true_btn
            // 
            select_true_btn.Location = new Point(171, 424);
            select_true_btn.Name = "select_true_btn";
            select_true_btn.Size = new Size(150, 46);
            select_true_btn.TabIndex = 18;
            select_true_btn.Text = "True";
            select_true_btn.UseVisualStyleBackColor = true;
            select_true_btn.Click += select_true_btn_Click;
            // 
            // select_false_btn
            // 
            select_false_btn.Location = new Point(171, 485);
            select_false_btn.Name = "select_false_btn";
            select_false_btn.Size = new Size(150, 46);
            select_false_btn.TabIndex = 19;
            select_false_btn.Text = "False";
            select_false_btn.UseVisualStyleBackColor = true;
            select_false_btn.Click += select_false_btn_Click;
            // 
            // delete_btn
            // 
            delete_btn.Location = new Point(731, 564);
            delete_btn.Name = "delete_btn";
            delete_btn.Size = new Size(150, 46);
            delete_btn.TabIndex = 20;
            delete_btn.Text = "Delete";
            delete_btn.UseVisualStyleBackColor = true;
            delete_btn.Click += delete_btn_Click_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(47, 380);
            label3.Name = "label3";
            label3.Size = new Size(180, 32);
            label3.TabIndex = 25;
            label3.Text = "Declare answer:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 80);
            label2.Name = "label2";
            label2.Size = new Size(170, 32);
            label2.TabIndex = 24;
            label2.Text = "Type question:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(535, 380);
            label4.Name = "label4";
            label4.Size = new Size(193, 32);
            label4.TabIndex = 26;
            label4.Text = "List of questions:";
            // 
            // true_false
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(delete_btn);
            Controls.Add(select_false_btn);
            Controls.Add(select_true_btn);
            Controls.Add(add_btn);
            Controls.Add(done_btn);
            Controls.Add(question_list);
            Controls.Add(question_input);
            Controls.Add(back_btn);
            Controls.Add(label1);
            Name = "true_false";
            Size = new Size(1135, 649);
            Load += true_false_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button back_btn;
        private Label label1;
        private RichTextBox question_input;
        private Button add_btn;
        private Button done_btn;
        private ListBox question_list;
        private Button select_true_btn;
        private Button select_false_btn;
        private Button delete_btn;
        private Label label3;
        private Label label2;
        private Label label4;
    }
}
