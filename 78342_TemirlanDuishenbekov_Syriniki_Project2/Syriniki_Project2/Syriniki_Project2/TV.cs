using System;

namespace Syriniki_Project2
{
    /// <summary>Derived class: a TV (Product + Size, Smart, Respond Time).</summary>
    public class TV : Product
    {
        public const string TypeName = "TV";

        public double Size { get; private set; }          // inches
        public bool Smart { get; private set; }
        public double RespondTime { get; private set; }   // milliseconds

        public TV(string id, string model, string brand, decimal price,
                  double size, bool smart, double respondTime)
            : base(TypeName, id, model, brand, price)
        {
            Size = size;
            Smart = smart;
            RespondTime = respondTime;
        }

        public override string ToFileLine()
        {
            return CommonFileFields() + Separator + NumberToText(Size) + Separator +
                   Smart + Separator + NumberToText(RespondTime);
        }

        public override string GetInformation()
        {
            return CommonInformation() + Environment.NewLine +
                   "Size: " + NumberToText(Size) + " inch" + Environment.NewLine +
                   "Smart: " + (Smart ? "Yes" : "No") + Environment.NewLine +
                   "Respond Time: " + NumberToText(RespondTime) + " ms";
        }

        /// <summary>Creates a TV from the fields of one file line.</summary>
        public static TV FromFileFields(string[] f)
        {
            return new TV(f[1], f[2], f[3], ParseDecimal(f[4]),
                          ParseDouble(f[5]), bool.Parse(f[6]), ParseDouble(f[7]));
        }
    }
}
