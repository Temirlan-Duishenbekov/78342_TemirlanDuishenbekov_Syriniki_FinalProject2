using System;

namespace Syriniki_Project2
{
    /// <summary>Derived class: a Stove (Product + Number of Heaters, Oven, Gas).</summary>
    public class Stove : Product
    {
        public const string TypeName = "Stove";

        public int NumberOfHeaters { get; private set; }
        public bool Oven { get; private set; }
        public bool Gas { get; private set; }

        public Stove(string id, string model, string brand, decimal price,
                     int numberOfHeaters, bool oven, bool gas)
            : base(TypeName, id, model, brand, price)
        {
            NumberOfHeaters = numberOfHeaters;
            Oven = oven;
            Gas = gas;
        }

        public override string ToFileLine()
        {
            return CommonFileFields() + Separator + NumberOfHeaters + Separator +
                   Oven + Separator + Gas;
        }

        public override string GetInformation()
        {
            return CommonInformation() + Environment.NewLine +
                   "Number of Heaters: " + NumberOfHeaters + Environment.NewLine +
                   "Oven: " + (Oven ? "Yes" : "No") + Environment.NewLine +
                   "Gas: " + (Gas ? "Yes (gas stove)" : "No (electric stove)");
        }

        /// <summary>Creates a Stove from the fields of one file line.</summary>
        public static Stove FromFileFields(string[] f)
        {
            return new Stove(f[1], f[2], f[3], ParseDecimal(f[4]),
                             int.Parse(f[5]), bool.Parse(f[6]), bool.Parse(f[7]));
        }
    }
}
