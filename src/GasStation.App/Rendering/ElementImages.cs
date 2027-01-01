using GasStation.Core.TemplateElements;
using System.Drawing;

namespace GasStationMs.App.Rendering
{
    // Grid pictures belong to the desktop front end, not to the domain model: the domain assembly
    // must stay free of GDI+ so that a different front end can reuse it.
    internal static class ElementImages
    {
        public static Bitmap Road { get; set; }
        public static Bitmap Entry { get; set; }
        public static Bitmap Exit { get; set; }
        public static Bitmap ServiceArea { get; set; }
        public static Bitmap CashCounter { get; set; }
        public static Bitmap FuelTank { get; set; }
        public static Bitmap FuelDispenser { get; set; }

        public static Bitmap For(IGasStationElement element)
        {
            if (element is FuelTank) return FuelTank;
            if (element is FuelDispenser) return FuelDispenser;
            if (element is CashCounter) return CashCounter;
            if (element is Entry) return Entry;
            if (element is Exit) return Exit;
            if (element is ServiceArea) return ServiceArea;
            if (element is Road) return Road;
            return null;
        }
    }
}
