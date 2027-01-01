using GasStationMs.App.Forms;
using GasStationMs.App.Modeling.Models.Views;
using System.Windows.Forms;
using GasStationMs.App.Modeling.MovingLogic;

namespace GasStationMs.App.Modeling.Models.PictureBoxes
{
    internal class RefuelerPictureBox : MoveablePictureBox
    {
        public RefuelerPictureBox(ModelingForm modelingForm, RefuelerView refuelerView)
        {
            Tag = refuelerView;
            Image = Properties.Resources.refueler_30x35_;
            Location = DestinationPointsDefiner.RefuelerSpawnPoint;
            SizeMode = PictureBoxSizeMode.AutoSize;

            MouseClick += ClickEventProvider.RefuelerPictureBox_Click;

            modelingForm.PlaygroundPanel.Controls.Add(this);
            BringToFront();
        }
    }
}
