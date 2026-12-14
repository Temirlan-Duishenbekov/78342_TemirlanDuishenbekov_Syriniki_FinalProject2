using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Syriniki_Project2
{
    /// <summary>
    /// All file operations of the program. ONE text file (products.txt) stores every product,
    /// one product per line. No database is used.
    /// </summary>
    public static class ProductFileManager
    {
        private const string FileName = "products.txt";

        // The file is placed next to the .exe
        private static readonly string FilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FileName);

        private static readonly Encoding FileEncoding = new UTF8Encoding(false);

        /// <summary>Saves one product at the end of the file (the file is created if needed).</summary>
        public static void Save(Product product)
        {
            using (StreamWriter writer = new StreamWriter(FilePath, true, FileEncoding))
            {
                writer.WriteLine(product.ToFileLine());
            }
        }

        /// <summary>Reads every product from the file. Returns an empty list if there is no file yet.</summary>
        public static List<Product> LoadAll()
        {
            List<Product> products = new List<Product>();
            if (!File.Exists(FilePath))
                return products;

            using (StreamReader reader = new StreamReader(FilePath, FileEncoding))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line.Trim().Length == 0)
                        continue;

                    try
                    {
                        products.Add(ParseLine(line));
                    }
                    catch (Exception)
                    {
                        // A damaged line must not stop the whole program - it is skipped.
                    }
                }
            }
            return products;
        }

        public static List<TV> LoadTVs()
        {
            return LoadAll().OfType<TV>().ToList();
        }

        public static List<Fridge> LoadFridges()
        {
            return LoadAll().OfType<Fridge>().ToList();
        }

        public static List<Stove> LoadStoves()
        {
            return LoadAll().OfType<Stove>().ToList();
        }

        /// <summary>True if a product with this ID is already stored (any type).</summary>
        public static bool IdExists(string id)
        {
            return LoadAll().Any(p => string.Equals(p.ID, id, StringComparison.OrdinalIgnoreCase));
        }

        // Turns one line of the file into the right derived object.
        private static Product ParseLine(string line)
        {
            string[] fields = line.Split(Product.Separator);
            if (fields.Length != 8)
                throw new FormatException("Wrong number of fields.");

            switch (fields[0])
            {
                case TV.TypeName: return TV.FromFileFields(fields);
                case Fridge.TypeName: return Fridge.FromFileFields(fields);
                case Stove.TypeName: return Stove.FromFileFields(fields);
                default: throw new FormatException("Unknown product type.");
            }
        }
    }
}
