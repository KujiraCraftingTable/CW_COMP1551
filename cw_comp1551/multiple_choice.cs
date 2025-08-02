using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;

namespace cw_comp1551
{
    public partial class multiple_choice : UserControl
    {
        public multiple_choice()
        {
            InitializeComponent();
        }

        // save setting

        private readonly string savePath = "multiple_choice_questions.json";

        private void SaveQuestionsToFile()
        {
            var json = JsonSerializer.Serialize(questionBank);
            File.WriteAllText(savePath, json);
        }

        private void LoadQuestionsFromFile()
        {
            if (File.Exists(savePath))
            {
                var json = File.ReadAllText(savePath);
                questionBank = JsonSerializer.Deserialize<List<MultipleChoiceQuestion>>(json);
                RefreshQuestionList();
            }
        }

        private void multiple_choice_Load(object sender, EventArgs e)
        {
            LoadQuestionsFromFile();
        }

        public class MultipleChoiceQuestion
        {
            public string QuestionText { get; set; }
            public string CorrectAnswer { get; set; } // "A", "B", "C", or "D"

            public override string ToString()
            {
                return $"{QuestionText} (Answer: {CorrectAnswer})";
            }
        }

        private Button selectedAnswerButton = null;
        private List<MultipleChoiceQuestion> questionBank = new List<MultipleChoiceQuestion>();
        private int editingIndex = -1;

        // select button logic
        private void SelectAnswer(Button button)
        {
            if (selectedAnswerButton != null)
                selectedAnswerButton.BackColor = SystemColors.Control;

            selectedAnswerButton = button;
            selectedAnswerButton.BackColor = Color.LightGreen;
        }

        private void select_a_btn_Click(object sender, EventArgs e) => SelectAnswer(select_a_btn);
        private void select_b_btn_Click(object sender, EventArgs e) => SelectAnswer(select_b_btn);
        private void select_c_btn_Click(object sender, EventArgs e) => SelectAnswer(select_c_btn);
        private void select_d_btn_Click(object sender, EventArgs e) => SelectAnswer(select_d_btn);

        // add or update question
        private void add_btn_Click(object sender, EventArgs e)
        {
            string questionText = question_input.Text.Trim();
            if (!string.IsNullOrEmpty(questionText) && selectedAnswerButton != null)
            {
                string correctAnswer = selectedAnswerButton.Text;

                var question = new MultipleChoiceQuestion
                {
                    QuestionText = questionText,
                    CorrectAnswer = correctAnswer
                };

                if (editingIndex >= 0)
                {
                    // update question
                    questionBank[editingIndex] = question;
                    editingIndex = -1;
                }
                else
                {
                    // add question
                    questionBank.Add(question);
                }
                SaveQuestionsToFile();
                RefreshQuestionList();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Please enter a question and select a correct answer.");
                return;
            }
        }

        // display selected question for editing
        private void question_list_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            editingIndex = question_list.SelectedIndex;
            if (editingIndex < 0 || editingIndex >= questionBank.Count) return;

            var selectedQuestion = questionBank[editingIndex];

            question_input.Text = selectedQuestion.QuestionText;

            switch (selectedQuestion.CorrectAnswer)
            {
                case "A": SelectAnswer(select_a_btn); break;
                case "B": SelectAnswer(select_b_btn); break;
                case "C": SelectAnswer(select_c_btn); break;
                case "D": SelectAnswer(select_d_btn); break;
            }
        }

        // helper methods
        private void RefreshQuestionList()
        {
            question_list.Items.Clear();
            foreach (var q in questionBank)
            {
                question_list.Items.Add(q);
            }
        }

        private void ClearInputs()
        {
            question_input.Clear();
            if (selectedAnswerButton != null)
            {
                selectedAnswerButton.BackColor = SystemColors.Control;
                selectedAnswerButton = null;
            }
            question_list.ClearSelected();
        }

        private void back_btn_Click(object sender, EventArgs e)
        {
            main parentForm = this.FindForm() as main;
            if (parentForm != null)
            {
                parentForm.LoadUserControl(new create_question());
            }
        }

        private void delete_btn_Click(object sender, EventArgs e)
        {
            int index = question_list.SelectedIndex;

            if (index >= 0 && index < questionBank.Count)
            {
                var result = MessageBox.Show("Are you sure you want to delete this question?",
                                             "Confirm Delete",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    questionBank.RemoveAt(index);
                    SaveQuestionsToFile();
                    RefreshQuestionList();
                    ClearInputs();
                    editingIndex = -1;
                }
            }
            else
            {
                MessageBox.Show("Please select a question to delete.");
            }
        }

        private void done_btn_Click_1(object sender, EventArgs e)
        {
            main parentForm = this.FindForm() as main;
            if (parentForm != null)
            {
                parentForm.LoadUserControl(new create_question());
            }
        }

    }
}
