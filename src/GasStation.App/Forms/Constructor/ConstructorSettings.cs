using System;
using System.Drawing;
using GasStation.Bll.Services.Interfaces;
using GasStationMs.App.Properties;
using GasStation.Core.TemplateElements;
using GasStation.Core.Topology;
using GasStationMs.App.Grid;

using GasStationMs.App.Rendering;

namespace GasStationMs.App.Constructor
{
    public partial class Constructor
    {
        public static readonly int CellSizeInPx = 30;

        public Constructor(string fullFilePath, Topology topology)
        {
            this.fullFilePath = fullFilePath ?? throw new NullReferenceException();

            if (topology == null)
                throw new NullReferenceException();

            InitializeComponent();
            fuelService = CompositionRoot.GetService<IFuelService>();

            SetupSettings();
            topologyBuilder = new TopologyBuilder(dgvField, topology);
        }

        public Constructor(string fullFilePath, int cols, int rows)
        {
            this.fullFilePath = fullFilePath ?? throw new NullReferenceException();

            if (cols < Topology.MinColsCount ||
                cols > Topology.MaxColsCount)
                throw new ArgumentOutOfRangeException();

            if (rows < Topology.MinRowsCount ||
                rows > Topology.MaxRowsCount)
                throw new ArgumentOutOfRangeException();

            InitializeComponent();
            fuelService = CompositionRoot.GetService<IFuelService>();

            SetupSettings();
            topologyBuilder = new TopologyBuilder(dgvField, cols, rows); ;
        }

        private void SetupSettings()
        {
            SetupCellsSize();
            SetupRbsNames();
            SetupTemplateElementsImages();
        }

        private void SetupCellsSize()
        {
            for (int i = 0; i < dgvField.ColumnCount; i++)
                dgvField.Columns[i].Width = CellSizeInPx;

            for (int j = 0; j < dgvField.RowCount; j++)
                dgvField.Rows[j].Height = CellSizeInPx;
        }

        private void SetupRbsNames()
        {
            rbFuelDispenser.Name = typeof(FuelDispenser).ToString();
            rbFuelTank.Name = typeof(FuelTank).ToString();
            rbCashCounter.Name = typeof(CashCounter).ToString();
            rbEntry.Name = typeof(Entry).ToString();
            rbExit.Name = typeof(Exit).ToString();
        }

        private void SetupTemplateElementsImages()
        {
            ElementImages.FuelDispenser = new Bitmap(Resources.Fuel, CellSizeInPx, CellSizeInPx);
            ElementImages.FuelTank = new Bitmap(Resources.FuelTank, CellSizeInPx, CellSizeInPx);
            ElementImages.CashCounter = new Bitmap(Resources.CashCounter, CellSizeInPx, CellSizeInPx);
            ElementImages.Entry = new Bitmap(Resources.Entry, CellSizeInPx, CellSizeInPx);
            ElementImages.Exit = new Bitmap(Resources.Exit, CellSizeInPx, CellSizeInPx);
            ElementImages.ServiceArea = new Bitmap(Resources.ServiceArea, CellSizeInPx, CellSizeInPx);
            ElementImages.Road = new Bitmap(Resources.Road, CellSizeInPx, CellSizeInPx);
        }
    }
}
