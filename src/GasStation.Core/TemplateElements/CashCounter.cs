using System;
namespace GasStation.Core.TemplateElements
{
    [Serializable()]
    public class CashCounter : IGasStationElement
    {
        #region статика

        public static readonly int MinCashInRubles = 0;
        public static readonly int MaxCashInRubles = 100000;

        public static readonly int MinPricePerLiterOfFuelInRubles = 10;
        public static readonly int MaxPricePerLiterOfFuelInRubles = 100;
        #endregion /статика

        private int cashInRubles;

        public int CashInRubles
        {
            get
            {
                return cashInRubles;
            }

            set
            {
                // The bounds describe the value coming in; comparing the stored field instead let any
                // amount through and never looked at what was assigned.
                if (value < MinCashInRubles)
                    throw new ArgumentOutOfRangeException(nameof(value));

                if (value > MaxCashInRubles)
                    throw new ArgumentOutOfRangeException(nameof(value));

                cashInRubles = value;
            }
        }

        public override string ToString()
        {
            return "Касса";
        }
    }
}
