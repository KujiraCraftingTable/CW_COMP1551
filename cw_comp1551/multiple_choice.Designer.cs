namespace cw_comp1551
{
    partial class multiple_choice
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
            textBox1 = new TextBox();
            question_input = new RichTextBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            select_a_btn = new Button();
            select_b_btn = new Button();
            select_c_btn = new Button();
            select_d_btn = new Button();
            question_list = new ListBox();
            done_btn = new Button();
            add_btn = new Button();
            label1 = new Label();
            back_btn = new Button();
            delete_btn = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(137, 171);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(0, 39);
            textBox1.TabIndex = 0;
            // 
            // question_input
            // 
            question_input.Location = new Point(53, 120);
            question_input.Name = "question_input";
            question_input.Size = new Size(1031, 253);
            question_input.TabIndex = 1;
            question_input.Text = "";
            // 
            // select_a_btn
            // 
            select_a_btn.Location = new Point(53, 422);
            select_a_btn.Name = "select_a_btn";
            select_a_btn.Size = new Size(150, 46);
            select_a_btn.TabIndex = 2;
            select_a_btn.Text = "A";
            select_a_btn.UseVisualStyleBackColor = true;
            select_a_btn.Click += select_a_btn_Click;
            // 
            // select_b_btn
            // 
            select_b_btn.Location = new Point(285, 422);
            select_b_btn.Name = "select_b_btn";
            select_b_btn.Size = new Size(150, 46);
            select_b_btn.TabIndex = 3;
            select_b_btn.Text = "B";
            select_b_btn.UseVisualStyleBackColor = true;
            select_b_btn.Click += select_b_btn_Click;
            // 
            // select_c_btn
            // 
            select_c_btn.Location = new Point(53, 505);
            select_c_btn.Name = "select_c_btn";
            select_c_btn.Size = new Size(150, 46);
            select_c_btn.TabIndex = 4;
            select_c_btn.Text = "C";
            select_c_btn.UseVisualStyleBackColor = true;
            select_c_btn.Click += select_c_btn_Click;
            // 
            // select_d_btn
            // 
            select_d_btn.Location = new Point(285, 505);
            select_d_btn.Name = "select_d_btn";
            select_d_btn.Size = new Size(150, 46);
            select_d_btn.TabIndex = 5;
            select_d_btn.Text = "D";
            select_d_btn.UseVisualStyleBackColor = true;
            select_d_btn.Click += select_d_btn_Click;
            // 
            // question_list
            // 
            question_list.FormattingEnabled = true;
            question_list.Location = new Point(541, 419);
            question_list.Name = "question_list";
            question_list.Size = new Size(543, 132);
            question_list.TabIndex = 6;
            question_list.SelectedIndexChanged += question_list_SelectedIndexChanged_1;
            // 
            // done_btn
            // 
            done_btn.Location = new Point(934, 572);
            done_btn.Name = "done_btn";
            done_btn.Size = new Size(150, 46);
            done_btn.TabIndex = 8;
            done_btn.Text = "Done";
            done_btn.UseVisualStyleBackColor = true;
            done_btn.Click += done_btn_Click_1;
            // 
            // add_btn
            // 
            add_btn.Location = new Point(541, 572);
            add_btn.Name = "add_btn";
            add_btn.Size = new Size(150, 46);
            add_btn.TabIndex = 9;
            add_btn.Text = "Add";
            add_btn.UseVisualStyleBackColor = true;
            add_btn.Click += add_btn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F);
            label1.Location = new Point(356, 18);
            label1.Name = "label1";
            label1.Size = new Size(380, 65);
            label1.TabIndex = 10;
            label1.Text = "Multiple Choices";
            // 
            // back_btn
            // 
            back_btn.Location = new Point(19, 18);
            back_btn.Name = "back_btn";
            back_btn.Size = new Size(43, 43);
            back_btn.TabIndex = 11;
            back_btn.Text = "<";
            back_btn.UseVisualStyleBackColor = true;
            back_btn.Click += back_btn_Click;
            // 
            // delete_btn
            // 
            delete_btn.Location = new Point(739, 572);
            delete_btn.Name = "delete_btn";
            delete_btn.Size = new Size(150, 46);
            delete_btn.TabIndex = 19;
            delete_btn.Text = "Delete";
            delete_btn.UseVisualStyleBackColor = true;
            delete_btn.Click += delete_btn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 85);
            label2.Name = "label2";
            label2.Size = new Size(170, 32);
            label2.TabIndex = 20;
            label2.Text = "Type question:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(53, 384);
            label3.Name = "label3";
            label3.Size = new Size(180, 32);
            label3.TabIndex = 21;
            label3.Text = "Declare answer:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(541, 384);
            label4.Name = "label4";
            label4.Size = new Size(193, 32);
            label4.TabIndex = 22;
            label4.Text = "List of questions:";
            // 
            // multiple_choice
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(delete_btn);
            Controls.Add(back_btn);
            Controls.Add(label1);
            Controls.Add(add_btn);
            Controls.Add(done_btn);
            Controls.Add(question_list);
            Controls.Add(select_d_btn);
            Controls.Add(select_c_btn);
            Controls.Add(select_b_btn);
            Controls.Add(select_a_btn);
            Controls.Add(question_input);
            Controls.Add(textBox1);
            Name = "multiple_choice";
            Size = new Size(1135, 649);
            Load += multiple_choice_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private RichTextBox question_input;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button select_a_btn;
        private Button select_b_btn;
        private Button select_c_btn;
        private Button select_d_btn;
        private ListBox question_list;
        private Button done_btn;
        private Button add_btn;
        private Label label1;
        private Button back_btn;
        private Button delete_btn;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
