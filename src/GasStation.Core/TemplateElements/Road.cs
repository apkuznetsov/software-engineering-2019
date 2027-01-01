using System;
namespace GasStation.Core.TemplateElements
{
    [Serializable()]
    public class Road : IGasStationElement
    {

        public override string ToString()
        {
            return "Дорога";
        }
    }
}
