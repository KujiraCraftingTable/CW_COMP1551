using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace cw_comp1551
{
    public partial class create_question : UserControl
    {
        public create_question()
        {
            InitializeComponent();
        }

        private void multiple_choice_btn_Click(object sender, EventArgs e)
        {
            main parentForm = this.FindForm() as main;
            if (parentForm != null)
            {
                parentForm.LoadUserControl(new multiple_choice());
            }
        }

        private void open_end_btn_Click(object sender, EventArgs e)
        {
            main parentForm = this.FindForm() as main;
            if (parentForm != null)
            {
                parentForm.LoadUserControl(new open_ended());
            }
        }

        private void true_false_btn_Click(object sender, EventArgs e)
        {
            main parentForm = this.FindForm() as main;
            if (parentForm != null)
            {
                parentForm.LoadUserControl(new true_false());
            }
        }

        private void back_btn_Click(object sender, EventArgs e)
        {
            // Open main form
            main mainForm = new main();
            mainForm.Show();

            // Hide the current form instead of closing it
            Form parentForm = this.FindForm();
            if (parentForm != null)
            {
                parentForm.Hide();
            }
        }
    }
}
