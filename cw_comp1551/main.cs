namespace cw_comp1551
{
    public partial class main : Form
    {
        public main()
        {
            InitializeComponent();
        }
        private void LoadPage(UserControl page)
        {
            panelContainer.Controls.Clear();    
            page.Dock = DockStyle.Fill;         
            panelContainer.Controls.Add(page);  
        }
        public void LoadUserControl(UserControl control)
        {
            panelContainer.Controls.Clear();      
            control.Dock = DockStyle.Fill;        
            panelContainer.Controls.Add(control); 
        }

        private void play_btn_Click(object sender, EventArgs e)
        {
            LoadPage(new play_screen());
        }

        private void create_btn_Click_1(object sender, EventArgs e)
        {
            LoadPage(new create_question());
        }

        private void instruction_btn_Click(object sender, EventArgs e)
        {
            LoadPage(new instruction());
        }
    }
}
