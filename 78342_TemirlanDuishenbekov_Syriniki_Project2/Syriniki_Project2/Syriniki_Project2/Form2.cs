using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace Syriniki_Project2
{
    /// <summary>Window for adding new products (TV, Fridge, Stove) to the file.</summary>
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            Type.DropDownStyle = ComboBoxStyle.DropDownList;
            Type.Items.AddRange(new object[] { TV.TypeName, Fridge.TypeName, Stove.TypeName });
            DisableProductGroups();
        }

        // ---------------------------------------------------------------- buttons

        // "Proceed": checks the first part and enables the part that belongs to the chosen type.
        private void Proceed_Click(object sender, EventArgs e)
        {
            string id, model, brand;
            decimal price;
            if (!ReadCommonFields(out id, out model, out brand, out price))
                return;

            DisableProductGroups();
            switch (Type.SelectedItem.ToString())
            {
                case TV.TypeName: ADD_TV_G.Enabled = true; break;
                case Fridge.TypeName: ADD_Fridge_G.Enabled = true; break;
                case Stove.TypeName: ADD_Stove_G.Enabled = true; break;
            }
        }

        private void Add_TV_Click(object sender, EventArgs e)
        {
            string id, model, brand;
            decimal price;
            double size, respondTime;

            if (!ReadCommonFields(out id, out model, out brand, out price)) return;
            if (!ReadPositiveNumber(TV_Size, "Size", out size)) return;
            if (!ReadPositiveNumber(Respond_Time, "Respond Time", out respondTime)) return;

            Save(new TV(id, model, brand, price, size, Smart.Checked, respondTime), "TV");
        }

        private void Add_Fridge_Click(object sender, EventArgs e)
        {
            string id, model, brand;
            decimal price;
            double capacity, electricity, noise;

            if (!ReadCommonFields(out id, out model, out brand, out price)) return;
            if (!ReadPositiveNumber(Capacity, "Capacity", out capacity)) return;
            if (!ReadPositiveNumber(Electricity, "Electricity", out electricity)) return;
            if (!ReadPositiveNumber(Niose, "Noise", out noise)) return;

            Save(new Fridge(id, model, brand, price, capacity, electricity, noise), "Fridge");
        }

        private void Add_Stove_Click(object sender, EventArgs e)
        {
            string id, model, brand;
            decimal price;

            if (!ReadCommonFields(out id, out model, out brand, out price)) return;

            int heaters;
            if (!int.TryParse(Number_of_Heaters.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out heaters)
                || heaters < 1 || heaters > 20)
            {
                ShowError("Number of Heaters must be a whole number from 1 to 20.", Number_of_Heaters);
                return;
            }

            Save(new Stove(id, model, brand, price, heaters, Oven.Checked, Gas.Checked), "Stove");
        }

        private void Back_To_menu_Click(object sender, EventArgs e)
        {
            Close();
        }

        // If the type is changed after "Proceed", the person must press "Proceed" again.
        private void Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisableProductGroups();
        }

        // ---------------------------------------------------------------- saving

        private void Save(Product product, string productName)
        {
            try
            {
                ProductFileManager.Save(product);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("The product could not be saved to the file:" + Environment.NewLine + ex.Message,
                                "File error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(productName + " was added successfully!", "Product added",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
        }

        // ---------------------------------------------------------------- reading + checking the input

        // Reads Type, ID, Model, Brand and Price. Shows a message and returns false if something is wrong.
        private bool ReadCommonFields(out string id, out string model, out string brand, out decimal price)
        {
            id = ID.Text.Trim();
            model = Model.Text.Trim();
            brand = Brand.Text.Trim();
            price = 0;

            if (Type.SelectedIndex < 0)
            {
                ShowError("Please choose the product type.", Type);
                return false;
            }
            if (!IsValidText(id))
            {
                ShowError("ID is required and must not contain the '|' character.", ID);
                return false;
            }
            if (!IsValidText(model))
            {
                ShowError("Model is required and must not contain the '|' character.", Model);
                return false;
            }
            if (!IsValidText(brand))
            {
                ShowError("Brand is required and must not contain the '|' character.", Brand);
                return false;
            }

            double priceValue;
            if (!ReadPositiveNumber(Price, "Price", out priceValue))
                return false;
            price = (decimal)priceValue;

            try
            {
                if (ProductFileManager.IdExists(id))
                {
                    ShowError("A product with ID \"" + id + "\" already exists. Please use another ID.", ID);
                    return false;
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                ShowError("The file could not be read:" + Environment.NewLine + ex.Message, ID);
                return false;
            }

            return true;
        }

        // Reads a number greater than 0 from a textBox (both "12.5" and "12,5" are accepted).
        private bool ReadPositiveNumber(TextBox box, string fieldName, out double value)
        {
            string text = box.Text.Trim().Replace(',', '.');
            if (!double.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value)
                || value <= 0 || value > 1000000)
            {
                ShowError(fieldName + " must be a number greater than 0 (for example 499.99).", box);
                return false;
            }
            return true;
        }

        private static bool IsValidText(string text)
        {
            return text.Length > 0 && text.IndexOf(Product.Separator) < 0;
        }

        private void ShowError(string message, Control controlToFocus)
        {
            MessageBox.Show(message, "Check the information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            controlToFocus.Focus();
        }

        // ---------------------------------------------------------------- helpers

        private void DisableProductGroups()
        {
            ADD_TV_G.Enabled = false;
            ADD_Fridge_G.Enabled = false;
            ADD_Stove_G.Enabled = false;
        }

        // Empties every field so the next product can be typed.
        private void ClearForm()
        {
            ID.Clear();
            Model.Clear();
            Brand.Clear();
            Price.Clear();
            TV_Size.Clear();
            Respond_Time.Clear();
            Capacity.Clear();
            Electricity.Clear();
            Niose.Clear();
            Number_of_Heaters.Clear();
            Smart.Checked = false;
            Oven.Checked = false;
            Gas.Checked = false;
            Type.SelectedIndex = -1;   // also disables the three groups
            DisableProductGroups();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
