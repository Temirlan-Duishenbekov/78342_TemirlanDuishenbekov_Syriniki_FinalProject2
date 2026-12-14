using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Syriniki_Project2
{
    /// <summary>Window for looking at the saved products.</summary>
    public partial class Form3 : Form
    {
        // A separate list for every product type
        private List<TV> tvList = new List<TV>();
        private List<Fridge> fridgeList = new List<Fridge>();
        private List<Stove> stoveList = new List<Stove>();

        public Form3()
        {
            InitializeComponent();

            F3_combobox.DropDownStyle = ComboBoxStyle.DropDownList;
            F3_combobox.Items.AddRange(new object[] { TV.TypeName, Fridge.TypeName, Stove.TypeName });
        }

        // "Show": loads the file and lists the products of the chosen type in the listBox.
        private void Show_Button_Click(object sender, EventArgs e)
        {
            if (F3_combobox.SelectedIndex < 0)
            {
                MessageBox.Show("Please choose the type of product first.", "Type is not chosen",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string type = F3_combobox.SelectedItem.ToString();
                listBox1.Items.Clear();

                switch (type)
                {
                    case TV.TypeName:
                        tvList = ProductFileManager.LoadTVs();
                        listBox1.Items.AddRange(tvList.Cast<object>().ToArray());
                        break;
                    case Fridge.TypeName:
                        fridgeList = ProductFileManager.LoadFridges();
                        listBox1.Items.AddRange(fridgeList.Cast<object>().ToArray());
                        break;
                    case Stove.TypeName:
                        stoveList = ProductFileManager.LoadStoves();
                        listBox1.Items.AddRange(stoveList.Cast<object>().ToArray());
                        break;
                }

                if (listBox1.Items.Count == 0)
                {
                    MessageBox.Show("There are no products of type \"" + type + "\" yet.", "Empty list",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("The file could not be read:" + Environment.NewLine + ex.Message,
                                "File error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // "Show information": all information about the selected product.
        private void Show_information_Click(object sender, EventArgs e)
        {
            Product selected = listBox1.SelectedItem as Product;
            if (selected == null)
            {
                MessageBox.Show("Please select a product from the list first.", "No product selected",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(selected.GetInformation(), selected.Type + " information",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // The old list does not belong to the new type, so it is cleared.
        private void F3_combobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
        }

        private void Main_Menu_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
