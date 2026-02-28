using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PLADS_1_Recursion_Var_1_26_01_2026_
{
    public partial class ExitForm : Form
    {
        public ExitForm()
        {
            InitializeComponent();
        }

        private void buttonYes_MouseClick(object sender, MouseEventArgs e)
        {
            Application.Exit();
        }

        private void buttonNo_MouseClick(object sender, MouseEventArgs e)
        {
            this.Close();
        }
    }
}
