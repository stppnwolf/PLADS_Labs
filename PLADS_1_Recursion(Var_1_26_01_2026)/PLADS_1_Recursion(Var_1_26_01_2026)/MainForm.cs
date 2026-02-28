namespace PLADS_1_Recursion_Var_1_26_01_2026_
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void buttonAboutProgram_MouseClick(object sender, MouseEventArgs e)
        {
            InfoForm info = new InfoForm();
            info.Show();
        }

        private void buttonExit_MouseClick(object sender, MouseEventArgs e)
        {
            ExitForm ex = new ExitForm();
            ex.Show();
        }
        //buttonExit_MouseClick
    }
}
