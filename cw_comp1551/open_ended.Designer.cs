namespace cw_comp1551
{
    partial class open_ended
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
            question_input = new RichTextBox();
            back_btn = new Button();
            add_btn = new Button();
            done_btn = new Button();
            question_list = new ListBox();
            answer_input = new RichTextBox();
            delete_btn = new Button();
            label3 = new Label();
            label2 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F);
            label1.Location = new Point(412, 16);
            label1.Name = "label1";
            label1.Size = new Size(296, 65);
            label1.TabIndex = 11;
            label1.Text = "Open-ended";
            // 
            // question_input
            // 
            question_input.Location = new Point(57, 111);
            question_input.Name = "question_input";
            question_input.Size = new Size(1031, 253);
            question_input.TabIndex = 12;
            question_input.Text = "";
            // 
            // back_btn
            // 
            back_btn.Location = new Point(17, 16);
            back_btn.Name = "back_btn";
            back_btn.Size = new Size(43, 43);
            back_btn.TabIndex = 13;
            back_btn.Text = "<";
            back_btn.UseVisualStyleBackColor = true;
            back_btn.Click += back_btn_Click;
            // 
            // add_btn
            // 
            add_btn.Location = new Point(545, 563);
            add_btn.Name = "add_btn";
            add_btn.Size = new Size(150, 46);
            add_btn.TabIndex = 16;
            add_btn.Text = "Add";
            add_btn.UseVisualStyleBackColor = true;
            add_btn.Click += add_btn_Click;
            // 
            // done_btn
            // 
            done_btn.Location = new Point(938, 563);
            done_btn.Name = "done_btn";
            done_btn.Size = new Size(150, 46);
            done_btn.TabIndex = 15;
            done_btn.Text = "Done";
            done_btn.UseVisualStyleBackColor = true;
            done_btn.Click += done_btn_Click;
            // 
            // question_list
            // 
            question_list.FormattingEnabled = true;
            question_list.Location = new Point(545, 411);
            question_list.Name = "question_list";
            question_list.Size = new Size(543, 132);
            question_list.TabIndex = 14;
            question_list.SelectedIndexChanged += question_list_SelectedIndexChanged;
            // 
            // answer_input
            // 
            answer_input.Location = new Point(57, 411);
            answer_input.Name = "answer_input";
            answer_input.Size = new Size(460, 198);
            answer_input.TabIndex = 17;
            answer_input.Text = "";
            // 
            // delete_btn
            // 
            delete_btn.Location = new Point(744, 563);
            delete_btn.Name = "delete_btn";
            delete_btn.Size = new Size(150, 46);
            delete_btn.TabIndex = 18;
            delete_btn.Text = "Delete";
            delete_btn.UseVisualStyleBackColor = true;
            delete_btn.Click += delete_btn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(57, 376);
            label3.Name = "label3";
            label3.Size = new Size(180, 32);
            label3.TabIndex = 23;
            label3.Text = "Declare answer:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 76);
            label2.Name = "label2";
            label2.Size = new Size(170, 32);
            label2.TabIndex = 22;
            label2.Text = "Type question:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(545, 376);
            label4.Name = "label4";
            label4.Size = new Size(193, 32);
            label4.TabIndex = 24;
            label4.Text = "List of questions:";
            // 
            // open_ended
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(delete_btn);
            Controls.Add(answer_input);
            Controls.Add(add_btn);
            Controls.Add(done_btn);
            Controls.Add(question_list);
            Controls.Add(back_btn);
            Controls.Add(question_input);
            Controls.Add(label1);
            Name = "open_ended";
            Size = new Size(1135, 649);
            Load += open_ended_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RichTextBox question_input;
        private Button back_btn;
        private Button add_btn;
        private Button done_btn;
        private ListBox question_list;
        private RichTextBox answer_input;
        private Button delete_btn;
        private Label label3;
        private Label label2;
        private Label label4;
    }
}
