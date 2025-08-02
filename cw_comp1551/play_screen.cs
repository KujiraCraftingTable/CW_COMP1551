using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static cw_comp1551.open_ended;

namespace cw_comp1551
{
    public partial class play_screen : UserControl
    {
        public play_screen()
        {
            InitializeComponent();
            result_panel.Visible = false;
        }

        private List<QuestionBase> allQuestions = new List<QuestionBase>();
        private int currentIndex = 0;
        private int correctCount = 0;

        private class PlayerAnswer
        {
            public string QuestionText { get; set; }
            public string CorrectAnswer { get; set; }
            public string UserAnswer { get; set; }
        }
        private List<PlayerAnswer> playerAnswers = new List<PlayerAnswer>();

        private void OnAnswerSelected(string answer)
        {
            var q = allQuestions[currentIndex];

            string correct = q.Type switch
            {
                "multiple" => q.CorrectAnswer,
                "truefalse" => q.TrueFalseAnswer.ToString(),
                "open" => string.Join(", ", q.Keywords),
                _ => ""
            };

            bool isCorrect = q.Type switch
            {
                "multiple" => answer == q.CorrectAnswer,
                "truefalse" => answer == q.TrueFalseAnswer.ToString(),
                "open" => q.Keywords.Any(k => answer.ToLower().Contains(k.ToLower())),
                _ => false
            };

            if (isCorrect) correctCount++;

            playerAnswers.Add(new PlayerAnswer
            {
                QuestionText = q.QuestionText,
                CorrectAnswer = correct,
                UserAnswer = answer
            });

            next_btn.Enabled = true;
        }

        private void LoadAllQuestions()
        {
            allQuestions.Clear();

            // load multiple choice
            if (File.Exists("multiple_choice_questions.json"))
            {
                var json = File.ReadAllText("multiple_choice_questions.json");
                var multiple = JsonSerializer.Deserialize<List<multiple_choice.MultipleChoiceQuestion>>(json);
                foreach (var q in multiple)
                {
                    allQuestions.Add(new QuestionBase
                    {
                        Type = "multiple",
                        QuestionText = q.QuestionText,
                        CorrectAnswer = q.CorrectAnswer
                    });
                }
            }

            // load open-ended
            if (File.Exists("open_ended_questions.json"))
            {
                var json = File.ReadAllText("open_ended_questions.json");
                var open = JsonSerializer.Deserialize<List<OpenEndedQuestion>>(json);
                foreach (var q in open)
                {
                    allQuestions.Add(new QuestionBase
                    {
                        Type = "open",
                        QuestionText = q.QuestionText,
                        Keywords = q.DeclaredKeywords
                    });
                }
            }

            // load true/false
            if (File.Exists("true_false_questions.json"))
            {
                var json = File.ReadAllText("true_false_questions.json");
                var tf = JsonSerializer.Deserialize<List<TrueFalseQuestion>>(json);
                foreach (var q in tf)
                {
                    allQuestions.Add(new QuestionBase
                    {
                        Type = "truefalse",
                        QuestionText = q.QuestionText,
                        TrueFalseAnswer = q.IsTrue
                    });
                }
            }

            // shuffle questions 
            allQuestions = allQuestions.OrderBy(q => Guid.NewGuid()).ToList();
        }

        private void ShowOnly(string type)
        {
            // hide everything
            select_a_btn.Visible = select_b_btn.Visible =
                select_c_btn.Visible = select_d_btn.Visible = false;

            select_true_btn.Visible = false;
            select_false_btn.Visible = false;

            answer_input.Visible = false;

            // display only needed type
            if (type == "multiple")
            {
                select_a_btn.Visible = select_b_btn.Visible =
                select_c_btn.Visible = select_d_btn.Visible = true;
            }
            else if (type == "truefalse")
            {
                select_true_btn.Visible = true;
                select_false_btn.Visible = true;
            }
            else if (type == "open")
            {
                answer_input.Visible = true;
            }
        }

        private void ShowMultipleChoiceUI()
        {
            ShowOnly("multiple");

            select_a_btn.BackColor = SystemColors.Control;
            select_b_btn.BackColor = SystemColors.Control;
            select_c_btn.BackColor = SystemColors.Control;
            select_d_btn.BackColor = SystemColors.Control;

            next_btn.Enabled = true;
        }

        private void ShowOpenEndedUI()
        {
            ShowOnly("open");

            answer_input.Clear();
            next_btn.Enabled = true;
        }

        private void ShowTrueFalseUI()
        {
            ShowOnly("truefalse");

            select_true_btn.BackColor = SystemColors.Control;
            select_false_btn.BackColor = SystemColors.Control;

            next_btn.Enabled = true;
        }

        private void DisplayCurrentQuestion()
        {
            back_btn.Visible = currentIndex > 0;

            var q = allQuestions[currentIndex];
            question_display.Text = $"Q{currentIndex + 1}: {q.QuestionText}";

            if (q.Type == "multiple")
            {
                ShowMultipleChoiceUI();
            }
            else if (q.Type == "open")
            {
                ShowOpenEndedUI();
            }
            else if (q.Type == "truefalse")
            {
                ShowTrueFalseUI();
            }
        }

        private void play_screen_Load(object sender, EventArgs e)
        {
            startTime = DateTime.Now;
            LoadAllQuestions();

            if (allQuestions.Count > 0)
            {
                DisplayCurrentQuestion();
            }
            else
            {
                MessageBox.Show("You need to input at least 1 question to start playing.", "No Questions Found", 
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // move back to main.cs
                main mainForm = new main();
                mainForm.Show();

                Form parentForm = this.FindForm();
                if (parentForm != null)
                {
                    parentForm.Hide(); 
                }
            }
        }

        private void next_btn_Click(object sender, EventArgs e)
        {
            var q = allQuestions[currentIndex];

            // detect user answer before going to next
            string userAnswer = "";

            if (q.Type == "multiple")
            {
                if (select_a_btn.BackColor == Color.LightGreen) userAnswer = "A";
                else if (select_b_btn.BackColor == Color.LightGreen) userAnswer = "B";
                else if (select_c_btn.BackColor == Color.LightGreen) userAnswer = "C";
                else if (select_d_btn.BackColor == Color.LightGreen) userAnswer = "D";
            }
            else if (q.Type == "truefalse")
            {
                if (select_true_btn.BackColor == Color.LightGreen) userAnswer = "True";
                else if (select_false_btn.BackColor == Color.LightGreen) userAnswer = "False";
            }
            else if (q.Type == "open")
            {
                userAnswer = answer_input.Text.Trim();
            }

            OnAnswerSelected(userAnswer);  // record the answer

            currentIndex++;

            if (currentIndex < allQuestions.Count)
            {
                DisplayCurrentQuestion();
            }
            else
            {
                ShowResultScreen();
            }
        }

        private DateTime startTime;

        private void ShowResultScreen()
        {
            result_panel.Visible = true;
            question_display.Visible = false;
            select_a_btn.Visible = select_b_btn.Visible = false;
            select_c_btn.Visible = select_d_btn.Visible = false;
            select_true_btn.Visible = false;
            select_false_btn.Visible = false;
            answer_input.Visible = false;
            next_btn.Visible = false;

            TimeSpan totalTime = DateTime.Now - startTime;
            double totalMinutes = totalTime.TotalMinutes;

            score_lbl.Text = $"You scored {correctCount} out of {allQuestions.Count}\n" +
                             $"Time: {totalMinutes:F1} minutes";
        }

        private void play_again_btn_Click_1(object sender, EventArgs e)
        {
            startTime = DateTime.Now;

            currentIndex = 0;
            correctCount = 0;
            playerAnswers.Clear();
            result_panel.Visible = false;
            question_display.Visible = true;
            next_btn.Visible = true;

            LoadAllQuestions();
            DisplayCurrentQuestion();
        }

        private void exit_btn_Click(object sender, EventArgs e)
        {
            main mainForm = new main();
            mainForm.Show();

            Form parentForm = this.FindForm();
            if (parentForm != null)
            {
                parentForm.Hide();
            }
        }

        private void show_result_btn_Click_1(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var a in playerAnswers)
            {
                sb.AppendLine($"Q: {a.QuestionText}");
                sb.AppendLine($"Your Answer: {a.UserAnswer}");
                sb.AppendLine($"Correct Answer: {a.CorrectAnswer}");
                sb.AppendLine("-----");
            }

            MessageBox.Show(sb.ToString(), "Detailed Results");
        }

        private void select_a_btn_Click_1(object sender, EventArgs e)
        {
            ResetMultipleChoiceSelection();
            select_a_btn.BackColor = Color.LightGreen;
        }
        private void select_b_btn_Click(object sender, EventArgs e)
        {
            ResetMultipleChoiceSelection();
            select_b_btn.BackColor = Color.LightGreen;
        }
        private void select_c_btn_Click_1(object sender, EventArgs e)
        {
            ResetMultipleChoiceSelection();
            select_c_btn.BackColor = Color.LightGreen;
        }
        private void select_d_btn_Click_1(object sender, EventArgs e)
        {
            ResetMultipleChoiceSelection();
            select_d_btn.BackColor = Color.LightGreen;
        }
        private void select_true_btn_Click_1(object sender, EventArgs e)
        {
            ResetTrueFalseSelection();
            select_true_btn.BackColor = Color.LightGreen;
        }
        private void select_false_btn_Click_1(object sender, EventArgs e)
        {
            ResetTrueFalseSelection();
            select_false_btn.BackColor = Color.LightGreen;
        }

        private void ResetMultipleChoiceSelection()
        {
            select_a_btn.BackColor = SystemColors.Control;
            select_b_btn.BackColor = SystemColors.Control;
            select_c_btn.BackColor = SystemColors.Control;
            select_d_btn.BackColor = SystemColors.Control;
        }

        private void ResetTrueFalseSelection()
        {
            select_true_btn.BackColor = SystemColors.Control;
            select_false_btn.BackColor = SystemColors.Control;
        }

        private void back_btn_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;

                // remove the last answer if we're going back
                if (playerAnswers.Count > currentIndex)
                {
                    // if the removed answer was correct, decrease the correct count
                    var removedAnswer = playerAnswers[currentIndex];
                    if (removedAnswer.UserAnswer == removedAnswer.CorrectAnswer)
                    {
                        correctCount--;
                    }

                    playerAnswers.RemoveAt(currentIndex);
                }

                DisplayCurrentQuestion();
                next_btn.Enabled = true;
            }
        }
    }
}
