using System;
using System.Windows.Forms;

namespace Syriniki_Project2
{
    /// <summary>Main menu: Add Products / See Products / Exit.</summary>
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Add_Products_Click(object sender, EventArgs e)
        {
            OpenForm(new Form2());
        }

        private void See_Products_Click(object sender, EventArgs e)
        {
            OpenForm(new Form3());
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Hides the menu while the other window is open and shows it again afterwards.
        private void OpenForm(Form form)
        {
            Hide();
            using (form)
            {
                form.ShowDialog();
            }
            Show();
        }
    }
}
