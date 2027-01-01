using System;
namespace GasStation.Core.TemplateElements
{
    [Serializable()]
    public class FuelDispenser : IGasStationElement
    {
        #region статика

        public static readonly int MinFuelFeedRateInLitersPerMinute = 25;
        public static readonly int MaxFuelFeedRateInLitersPerMinute = 160;
        #endregion /статика

        private int fuelFeedRateInLitersPerMinute;

        public FuelDispenser()
        {
            fuelFeedRateInLitersPerMinute = MinFuelFeedRateInLitersPerMinute;
        }

        public int FuelFeedRateInLitersPerMinute
        {
            get
            {
                return fuelFeedRateInLitersPerMinute;
            }

            set
            {
                if (value < MinFuelFeedRateInLitersPerMinute)
                    throw new ArgumentOutOfRangeException();

                if (value > MaxFuelFeedRateInLitersPerMinute)
                    throw new ArgumentOutOfRangeException();

                fuelFeedRateInLitersPerMinute = value;
            }
        }

        public override string ToString()
        {
            return "ТРК";
        }
    }
}
