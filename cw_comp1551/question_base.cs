using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cw_comp1551
{
    public class QuestionBase
    {
        public string Type { get; set; } // "multiple", "truefalse", "open"
        public string QuestionText { get; set; }

        // For multiple choice
        public string CorrectAnswer { get; set; }

        // For open-ended
        public List<string> Keywords { get; set; }

        // For true/false
        public bool? TrueFalseAnswer { get; set; }
    }

    public class TrueFalseQuestion
    {
        public string QuestionText { get; set; }
        public bool IsTrue { get; set; }  // true = "True", false = "False"
    }
}
