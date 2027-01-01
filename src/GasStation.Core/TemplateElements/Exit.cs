using System;
namespace GasStation.Core.TemplateElements
{
    [Serializable()]
    public class Exit : IGasStationElement
    {

        public override string ToString()
        {
            return "Выезд";
        }
    }
}
