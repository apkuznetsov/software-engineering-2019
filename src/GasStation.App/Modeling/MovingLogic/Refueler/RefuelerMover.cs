using GasStationMs.App.Forms;
using GasStationMs.App.Modeling.Models.PictureBoxes;
using GasStationMs.App.Modeling.Models.Views;
using System.Drawing;
using System.Windows.Forms;
using GasStation.Core.Modeling;
using GasStation.Core.TemplateElements;

namespace GasStationMs.App.Modeling.MovingLogic.Refueler
{
    internal static class RefuelerMover
    {
        private static ModelingForm _modelingForm;

        private static int _refuelerSpeed = 2;

        internal static void SetUpRefuelerMover(ModelingForm modelingForm)
        {
            _modelingForm = modelingForm;
        }

        internal static void MoveRefuelerToDestination(RefuelerPictureBox refueler)
        {
            var refuelerView = refueler.Tag as RefuelerView;

            if (refueler.IsFilling)
            {
                var fillingFuelTank = refuelerView.FuelTank;

                ModelingProcessor.RefillFuelTank(refueler, fillingFuelTank);

                return;
            }

            var destPoint = refueler.GetDestinationPoint();
            PictureBox destSpot = refueler.DestinationSpot;

            var refuelerSpeed = _refuelerSpeed;

            #region MotionLogic

            destPoint = MoveRefueler(refueler, destPoint, refuelerSpeed);

            #endregion /MotionLogic


            if (refueler.DestinationSpot == null)
            {
                destSpot = refueler.CreateDestinationSpot(destPoint);
                _modelingForm.PlaygroundPanel.Controls.Add(destSpot);
            }

            if (refueler.Bounds.IntersectsWith(destSpot.Bounds))
            {
                refueler.RemoveDestinationPoint(_modelingForm);

                var fuelTank = ((RefuelerView)refueler.Tag).FuelTank;
                var pointOfFilling = fuelTank.PointOfRefilling;

                if (destPoint.Equals(pointOfFilling))
                {
                    ModelingProcessor.StartRefilling(refueler, fuelTank);
                    //test
                }


                if (refueler.Bottom < -(2 * ElementSizeDefiner.RefuelerHeight))
                {
                    _modelingForm.PlaygroundPanel.Controls.Remove(refueler);
                    refueler.Dispose();
                }
            }
        }

        internal static Point MoveRefueler(RefuelerPictureBox refueler, Point destPoint, int refuelerSpeed)
        {
            // Go left
            if (refueler.Left >= destPoint.X)
            {
                refueler.Left -= refuelerSpeed;
            }

            // Go Right
            if (refueler.Right <= destPoint.X)
            {
                refueler.Left += refuelerSpeed;
            }

            // Go Up
            if (refueler.Top >= destPoint.Y)
            {
                refueler.Top -= refuelerSpeed;
            }

            // Go Down
            if (refueler.Bottom <= destPoint.Y)
            {
                refueler.Top += refuelerSpeed;

            }

            return destPoint;
        }

        internal static void SetRefuelerSpeed(int refuelerSpeed)
        {
            _refuelerSpeed = refuelerSpeed;
        }
    }
}
