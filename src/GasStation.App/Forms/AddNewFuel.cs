using GasStation.Bll.Services.Interfaces;
using GasStation.CommonLayer.Dto;
using GasStation.Core.Model;
using GasStation.Core.TemplateElements;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GasStationMs.App.Forms
{
    public partial class AddNewFuel : Form
    {
        private static readonly int MinNameLen = 1;
        private static readonly int MaxNameLen = 20;

        private readonly IFuelService fuelService;
        private FuelTank fuelTank;

        public AddNewFuel(IFuelService fuelService, FuelTank fuelTank)
        {
            if (fuelService == null ||
                fuelTank == null)
            {
                throw new NullReferenceException();
            }

            InitializeComponent();

            this.fuelService = fuelService;
            this.fuelTank = fuelTank;

            labelWrongFuelName.Visible = false;
            nudCostPerLiter.Minimum = CashCounter.MinPricePerLiterOfFuelInRubles;
            nudCostPerLiter.Maximum = CashCounter.MaxPricePerLiterOfFuelInRubles;
        }

        private async void btnAddNewFuel_Click(object sender, System.EventArgs e)
        {
            if (await AddNewFuelToDb())
            {
                Dispose();
                Close();
            }
        }

        private async Task<bool> AddNewFuelToDb()
        {
            if (IsRightFuelName())
            {
                string newFuelName = tbFuelName.Text;
                double newFuelCostPerLiter = (double)nudCostPerLiter.Value;

                var saved = await fuelService.AddFuelAsync(new FuelDto
                {
                    Name = newFuelName,
                    Price = newFuelCostPerLiter
                });

                fuelTank.Fuel = new FuelModel(saved.Id ?? -1, newFuelName, newFuelCostPerLiter);

                MessageBox.Show(
                    "УСПЕШНО ДОБАВЛЕНО В БД" + Environment.NewLine +
                    newFuelName + ", " + newFuelCostPerLiter + " руб./литр");

                return true;
            }
            else
            {
                labelWrongFuelName.Visible = true;
                labelWrongFuelName.Text = "название должно быть не менее 1 символа и не более 20";

                return false;
            }
        }

        private void tbFuelName_KeyPress(object sender, KeyPressEventArgs e)
        {
            labelWrongFuelName.Visible = false;
        }

        private bool IsRightFuelName()
        {
            if (tbFuelName.Text.Length >= MinNameLen &&
                tbFuelName.Text.Length <= MaxNameLen)
            {
                return true;
            }
            else
                return false;
        }
    }
}
