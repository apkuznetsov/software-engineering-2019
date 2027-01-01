using GasStationMs.App.Modeling.Models.Views;

namespace GasStationMs.App.Modeling.MovingLogic.Refueler
{
    internal static class RefuelerCreator
    {
        internal static void SpawnRefueler(FuelTankView fuelTank)
        {
            var refuelerView = ElementViewProducer.CreateRefuelerView(fuelTank);
            var refueler = ElementPictureBoxProducer.CreateRefuelerPictureBox(refuelerView);
        }
    }
}
