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
using static cw_comp1551.multiple_choice;

namespace cw_comp1551
{
    public partial class open_ended : UserControl
    {
        // save setting

        private readonly string savePath = "open_ended_questions.json";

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
                questionBank = JsonSerializer.Deserialize<List<OpenEndedQuestion>>(json);
                RefreshQuestionList();
            }
        }

        private void open_ended_Load(object sender, EventArgs e)
        {
            LoadQuestionsFromFile();
        }

        public class OpenEndedQuestion
        {
            public string QuestionText { get; set; }
            public List<string> DeclaredKeywords { get; set; } 

            public override string ToString()
            {
                return $"{QuestionText} (Keywords: {string.Join(", ", DeclaredKeywords)})";
            }
        }

        private List<OpenEndedQuestion> questionBank = new List<OpenEndedQuestion>();
        private int editingIndex = -1;

        public open_ended()
        {
            InitializeComponent();
        }

        private void add_btn_Click(object sender, EventArgs e)
        {
            string questionText = question_input.Text.Trim();
            string answerRaw = answer_input.Text.Trim();

            if (string.IsNullOrEmpty(questionText) || string.IsNullOrEmpty(answerRaw))
            {
                MessageBox.Show("Please enter a question and at least one keyword.");
                return;
            }

            // split keywords by comma and trim spaces
            List<string> keywords = answerRaw
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(k => k.Trim())
                .ToList();

            var question = new OpenEndedQuestion
            {
                QuestionText = questionText,
                DeclaredKeywords = keywords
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

        private void question_list_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (question_list.SelectedIndex >= 0)
            {
                editingIndex = question_list.SelectedIndex;
                var selectedQuestion = questionBank[editingIndex];

                question_input.Text = selectedQuestion.QuestionText;
                answer_input.Text = string.Join(", ", selectedQuestion.DeclaredKeywords);
            }
        }

        private void RefreshQuestionList()
        {
            question_list.Items.Clear();
            foreach (var q in questionBank)
            {
                question_list.Items.Add(q); // Displays via ToString()
            }
        }

        private void ClearInputs()
        {
            question_input.Clear();
            answer_input.Clear();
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

        private void done_btn_Click(object sender, EventArgs e)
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
    }
}
