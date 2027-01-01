using GasStationMs.App.Modeling.Models.PictureBoxes;
using GasStationMs.App.Modeling.Models.Views;
using System.Drawing;
using static GasStationMs.App.Modeling.MovingLogic.DestinationPointsDefiner;
using static GasStation.Core.Modeling.ElementSizeDefiner;
using GasStation.Core.Modeling;
using GasStation.Core.TemplateElements;

namespace GasStationMs.App.Modeling.MovingLogic.Refueler
{
    internal static class RefuelerRouter
    {
        internal static void RouteRefueler(RefuelerPictureBox refueler)
        {
            var isFilled = refueler.IsFilled;

            if (refueler.IsFilling || refueler.HasDestPoints())
            {
                return;
            }

            if (!isFilled)
            {
                GoToFuelTank(refueler);
            }
            else
            {
                LeaveServiceArea(refueler);
            }
        }

        private static void GoToFuelTank(RefuelerPictureBox refueler)
        {
            var fuelTank = ((RefuelerView)refueler.Tag).FuelTank;
            var pointOfFilling = fuelTank.PointOfRefilling;

            var destPointX = pointOfFilling.X;
            var destPointY = pointOfFilling.Y;
            var destPoint = new Point(destPointX, destPointY);

            // The main point of fueling
            refueler.AddDestinationPoint(destPoint);

            // Service area enter point
            destPoint = new Point(destPointX, RefuelerSpawnPoint.Y);
            refueler.AddDestinationPoint(destPoint);
        }

        private static void LeaveServiceArea(RefuelerPictureBox refueler)
        {
            var destPointY = -(2 * RefuelerHeight);
            var destPoint = new Point(refueler.Left + FuelingPointDeltaX, destPointY);

            refueler.AddDestinationPoint(destPoint);
        }
    }
}
