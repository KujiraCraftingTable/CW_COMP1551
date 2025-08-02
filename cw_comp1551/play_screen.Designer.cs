namespace cw_comp1551
{
    partial class play_screen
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
            next_btn = new Button();
            select_d_btn = new Button();
            select_c_btn = new Button();
            select_b_btn = new Button();
            select_a_btn = new Button();
            question_lbl = new Label();
            select_true_btn = new Button();
            select_false_btn = new Button();
            back_btn = new Button();
            question_display = new RichTextBox();
            answer_input = new RichTextBox();
            result_panel = new Panel();
            exit_btn = new Button();
            show_result_btn = new Button();
            play_again_btn = new Button();
            score_lbl = new Label();
            result_panel.SuspendLayout();
            SuspendLayout();
            // 
            // next_btn
            // 
            next_btn.Location = new Point(960, 580);
            next_btn.Name = "next_btn";
            next_btn.Size = new Size(150, 46);
            next_btn.TabIndex = 17;
            next_btn.Text = "Next";
            next_btn.UseVisualStyleBackColor = true;
            next_btn.Click += next_btn_Click;
            // 
            // select_d_btn
            // 
            select_d_btn.Location = new Point(658, 552);
            select_d_btn.Name = "select_d_btn";
            select_d_btn.Size = new Size(150, 46);
            select_d_btn.TabIndex = 16;
            select_d_btn.Text = "D";
            select_d_btn.UseVisualStyleBackColor = true;
            select_d_btn.Click += select_d_btn_Click_1;
            // 
            // select_c_btn
            // 
            select_c_btn.Location = new Point(330, 552);
            select_c_btn.Name = "select_c_btn";
            select_c_btn.Size = new Size(150, 46);
            select_c_btn.TabIndex = 15;
            select_c_btn.Text = "C";
            select_c_btn.UseVisualStyleBackColor = true;
            select_c_btn.Click += select_c_btn_Click_1;
            // 
            // select_b_btn
            // 
            select_b_btn.Location = new Point(658, 448);
            select_b_btn.Name = "select_b_btn";
            select_b_btn.Size = new Size(150, 46);
            select_b_btn.TabIndex = 14;
            select_b_btn.Text = "B";
            select_b_btn.UseVisualStyleBackColor = true;
            select_b_btn.Click += select_b_btn_Click;
            // 
            // select_a_btn
            // 
            select_a_btn.Location = new Point(330, 448);
            select_a_btn.Name = "select_a_btn";
            select_a_btn.Size = new Size(150, 46);
            select_a_btn.TabIndex = 13;
            select_a_btn.Text = "A";
            select_a_btn.UseVisualStyleBackColor = true;
            select_a_btn.Click += select_a_btn_Click_1;
            // 
            // question_lbl
            // 
            question_lbl.AutoSize = true;
            question_lbl.Location = new Point(124, 152);
            question_lbl.Name = "question_lbl";
            question_lbl.Size = new Size(0, 32);
            question_lbl.TabIndex = 20;
            // 
            // select_true_btn
            // 
            select_true_btn.Location = new Point(330, 500);
            select_true_btn.Name = "select_true_btn";
            select_true_btn.Size = new Size(150, 46);
            select_true_btn.TabIndex = 21;
            select_true_btn.Text = "True";
            select_true_btn.UseVisualStyleBackColor = true;
            select_true_btn.Click += select_true_btn_Click_1;
            // 
            // select_false_btn
            // 
            select_false_btn.Location = new Point(658, 500);
            select_false_btn.Name = "select_false_btn";
            select_false_btn.Size = new Size(150, 46);
            select_false_btn.TabIndex = 22;
            select_false_btn.Text = "False";
            select_false_btn.UseVisualStyleBackColor = true;
            select_false_btn.Click += select_false_btn_Click_1;
            // 
            // back_btn
            // 
            back_btn.Location = new Point(31, 580);
            back_btn.Name = "back_btn";
            back_btn.Size = new Size(150, 46);
            back_btn.TabIndex = 23;
            back_btn.Text = "Back";
            back_btn.UseVisualStyleBackColor = true;
            back_btn.Click += back_btn_Click;
            // 
            // question_display
            // 
            question_display.Location = new Point(55, 86);
            question_display.Name = "question_display";
            question_display.Size = new Size(1031, 275);
            question_display.TabIndex = 12;
            question_display.Text = "";
            // 
            // answer_input
            // 
            answer_input.Location = new Point(55, 384);
            answer_input.Name = "answer_input";
            answer_input.Size = new Size(1031, 176);
            answer_input.TabIndex = 25;
            answer_input.Text = "";
            // 
            // result_panel
            // 
            result_panel.Controls.Add(exit_btn);
            result_panel.Controls.Add(show_result_btn);
            result_panel.Controls.Add(play_again_btn);
            result_panel.Controls.Add(score_lbl);
            result_panel.Location = new Point(0, 0);
            result_panel.Name = "result_panel";
            result_panel.Size = new Size(1135, 649);
            result_panel.TabIndex = 26;
            // 
            // exit_btn
            // 
            exit_btn.Location = new Point(960, 580);
            exit_btn.Name = "exit_btn";
            exit_btn.Size = new Size(150, 46);
            exit_btn.TabIndex = 3;
            exit_btn.Text = "Exit";
            exit_btn.UseVisualStyleBackColor = true;
            exit_btn.Click += exit_btn_Click;
            // 
            // show_result_btn
            // 
            show_result_btn.Location = new Point(486, 448);
            show_result_btn.Name = "show_result_btn";
            show_result_btn.Size = new Size(156, 46);
            show_result_btn.TabIndex = 2;
            show_result_btn.Text = "Show Result";
            show_result_btn.UseVisualStyleBackColor = true;
            show_result_btn.Click += show_result_btn_Click_1;
            // 
            // play_again_btn
            // 
            play_again_btn.Location = new Point(486, 338);
            play_again_btn.Name = "play_again_btn";
            play_again_btn.Size = new Size(156, 46);
            play_again_btn.TabIndex = 1;
            play_again_btn.Text = "Play Again";
            play_again_btn.UseVisualStyleBackColor = true;
            play_again_btn.Click += play_again_btn_Click_1;
            // 
            // score_lbl
            // 
            score_lbl.AutoSize = true;
            score_lbl.Font = new Font("Segoe UI", 25F);
            score_lbl.Location = new Point(220, 60);
            score_lbl.Name = "score_lbl";
            score_lbl.Size = new Size(214, 89);
            score_lbl.TabIndex = 0;
            score_lbl.Text = "label2";
            // 
            // play_screen
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(result_panel);
            Controls.Add(answer_input);
            Controls.Add(back_btn);
            Controls.Add(select_false_btn);
            Controls.Add(select_true_btn);
            Controls.Add(question_lbl);
            Controls.Add(next_btn);
            Controls.Add(select_d_btn);
            Controls.Add(select_c_btn);
            Controls.Add(select_b_btn);
            Controls.Add(select_a_btn);
            Controls.Add(question_display);
            Name = "play_screen";
            Size = new Size(1135, 649);
            Load += play_screen_Load;
            result_panel.ResumeLayout(false);
            result_panel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button next_btn;
        private Button select_d_btn;
        private Button select_c_btn;
        private Button select_b_btn;
        private Button select_a_btn;
        private Label question_lbl;
        private Button select_true_btn;
        private Button select_false_btn;
        private Button back_btn;
        private RichTextBox question_display;
        private RichTextBox answer_input;
        private Panel result_panel;
        private Button exit_btn;
        private Button show_result_btn;
        private Button play_again_btn;
        private Label score_lbl;
    }
}
