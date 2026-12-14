using System;
using System.Globalization;

namespace Syriniki_Project2
{
    /// <summary>
    /// Base class for every product in the shop.
    /// Holds the information that all products have in common.
    /// </summary>
    public abstract class Product
    {
        // Character that separates the fields inside one line of the data file.
        public const char Separator = '|';

        public string Type { get; protected set; }
        public string ID { get; protected set; }
        public string Model { get; protected set; }
        public string Brand { get; protected set; }
        public decimal Price { get; protected set; }

        protected Product(string type, string id, string model, string brand, decimal price)
        {
            Type = type;
            ID = id;
            Model = model;
            Brand = brand;
            Price = price;
        }

        /// <summary>Converts the product into one line of text for the file.</summary>
        public abstract string ToFileLine();

        /// <summary>Returns all information about the product (used by "Show information").</summary>
        public abstract string GetInformation();

        /// <summary>The common part of the file line: Type|ID|Model|Brand|Price</summary>
        protected string CommonFileFields()
        {
            return string.Join(Separator.ToString(), Type, ID, Model, Brand, PriceToText(Price));
        }

        /// <summary>The common part of the information text.</summary>
        protected string CommonInformation()
        {
            return "Type: " + Type + Environment.NewLine +
                   "ID: " + ID + Environment.NewLine +
                   "Model: " + Model + Environment.NewLine +
                   "Brand: " + Brand + Environment.NewLine +
                   "Price: " + Price.ToString("0.00", CultureInfo.InvariantCulture);
        }

        // Text shown inside the listBox
        public override string ToString()
        {
            return "ID " + ID + "  |  " + Brand + " " + Model;
        }

        // Numbers are always written to the file in the same format (dot as decimal separator),
        // so the file works on every computer regardless of the Windows regional settings.
        protected static string PriceToText(decimal value)
        {
            return value.ToString("0.##", CultureInfo.InvariantCulture);
        }

        protected static string NumberToText(double value)
        {
            return value.ToString("0.##", CultureInfo.InvariantCulture);
        }

        protected static decimal ParseDecimal(string text)
        {
            return decimal.Parse(text, NumberStyles.Number, CultureInfo.InvariantCulture);
        }

        protected static double ParseDouble(string text)
        {
            return double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
        }
    }
}
