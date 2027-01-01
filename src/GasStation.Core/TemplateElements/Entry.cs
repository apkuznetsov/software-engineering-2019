using System;
namespace GasStation.Core.TemplateElements
{
    [Serializable()]
    public class Entry : IGasStationElement
    {

        public override string ToString()
        {
            return "Въезд";
        }
    }
}
