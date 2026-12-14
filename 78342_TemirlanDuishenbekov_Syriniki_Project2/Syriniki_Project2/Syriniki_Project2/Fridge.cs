using System;

namespace Syriniki_Project2
{
    /// <summary>Derived class: a Fridge (Product + Capacity, Electricity, Noise).</summary>
    public class Fridge : Product
    {
        public const string TypeName = "Fridge";

        public double Capacity { get; private set; }      // liters
        public double Electricity { get; private set; }   // kWh per year
        public double Noise { get; private set; }         // dB

        public Fridge(string id, string model, string brand, decimal price,
                      double capacity, double electricity, double noise)
            : base(TypeName, id, model, brand, price)
        {
            Capacity = capacity;
            Electricity = electricity;
            Noise = noise;
        }

        public override string ToFileLine()
        {
            return CommonFileFields() + Separator + NumberToText(Capacity) + Separator +
                   NumberToText(Electricity) + Separator + NumberToText(Noise);
        }

        public override string GetInformation()
        {
            return CommonInformation() + Environment.NewLine +
                   "Capacity: " + NumberToText(Capacity) + " L" + Environment.NewLine +
                   "Electricity: " + NumberToText(Electricity) + " kWh/year" + Environment.NewLine +
                   "Noise: " + NumberToText(Noise) + " dB";
        }

        /// <summary>Creates a Fridge from the fields of one file line.</summary>
        public static Fridge FromFileFields(string[] f)
        {
            return new Fridge(f[1], f[2], f[3], ParseDecimal(f[4]),
                              ParseDouble(f[5]), ParseDouble(f[6]), ParseDouble(f[7]));
        }
    }
}
