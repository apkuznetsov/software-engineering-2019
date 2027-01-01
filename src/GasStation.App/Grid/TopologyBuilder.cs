using GasStation.Core.TemplateElements;
using GasStation.Core.Topology.TopologyBuilderHelpers;
using System;
using System.Windows.Forms;

using GasStationMs.App.Rendering;
using GasStation.Core.Topology;

namespace GasStationMs.App.Grid
{
    public partial class TopologyBuilder
    {
        private DataGridView grid;
        private int serviceAreaInCells;
        private int serviceAreaBorderColIndex;

        public TopologyBuilder(DataGridView dgv)
        {
            grid = dgv ?? throw new NullReferenceException();

            AddDgvCols(Topology.MinColsCount);
            grid.RowCount = Topology.MinRowsCount;

            SetupDgv();
            serviceAreaInCells = RecalculateServiceArea();
            SetupServiceArea();
            SetupRoad();
        }

        public TopologyBuilder(DataGridView grid, int cols, int rows)
        {
            this.grid = grid ?? throw new NullReferenceException();

            if (cols < Topology.MinColsCount ||
                cols > Topology.MaxColsCount)
            {
                throw new ArgumentOutOfRangeException();
            }

            if (rows < Topology.MinRowsCount ||
                rows > Topology.MaxRowsCount)
            {
                throw new ArgumentOutOfRangeException();
            }

            AddDgvCols(cols);
            this.grid.RowCount = rows;

            SetupDgv();
            serviceAreaInCells = RecalculateServiceArea();
            SetupServiceArea();
            SetupRoad();
        }

        public TopologyBuilder(DataGridView grid, Topology topology)
        {
            this.grid = grid ?? throw new NullReferenceException();

            if (topology == null)
                throw new NullReferenceException();

            AddDgvCols(topology.ColsCount);
            this.grid.RowCount = topology.RowsCount;

            SetupDgv();
            serviceAreaInCells = RecalculateServiceArea();
            SetupServiceArea();
            SetupRoad();

            SetField(topology);
        }

        private void SetupDgv()
        {
            grid.RowHeadersVisible = false;
            grid.ColumnHeadersVisible = false;

            grid.AllowUserToResizeColumns = false;
            grid.AllowUserToResizeRows = false;

            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void AddDgvCols(int colsCount)
        {
            for (int i = 0; i < colsCount; i++)
                grid.Columns.Add(new BlankTopologyBuilderCol());
        }

        private void AddDgvRows(int rowsCount)
        {
            for (int i = 0; i < rowsCount; i++)
                grid.Rows.Add();
        }

        private void SetupServiceArea()
        {
            int lastRowIndex = grid.RowCount - 1;

            int сellsLeftToAdd = serviceAreaInCells;
            int cellsAdded = 0;

            DataGridViewImageCell cell;

            for (int currCol = grid.ColumnCount - 1; currCol >= 0; currCol--)
            {
                for (int currRow = 0; currRow < lastRowIndex; currRow++)
                {
                    cell = (DataGridViewImageCell)grid.Rows[currRow].Cells[currCol];
                    cell.Tag = new ServiceArea();
                    cell.Value = ElementImages.ServiceArea;

                    cellsAdded++;
                    сellsLeftToAdd--;
                }

                if (сellsLeftToAdd <= 0)
                {
                    serviceAreaInCells = cellsAdded;
                    serviceAreaBorderColIndex = currCol;
                    break;
                }
            }
        }

        private void SetupRoad()
        {
            DataGridViewImageCell cell;
            for (int currCol = 0, lastRow = RoadRowIndex; currCol < grid.ColumnCount; currCol++)
            {
                cell = (DataGridViewImageCell)grid.Rows[lastRow].Cells[currCol];
                cell.Tag = new Road();
                cell.Value = ElementImages.Road;
            }
        }

        private void SetField(Topology topology)
        {
            grid.ColumnCount = topology.ColsCount;
            grid.RowCount = topology.RowsCount;

            SetupServiceArea();
            SetupRoad();

            IGasStationElement gse;
            for (int y = 0; y <= topology.LastY; y++)
                for (int x = 0; x <= topology.LastX; x++)
                {
                    gse = topology[x, y];

                    if (gse == null)
                        AddBlank(x, y);
                    else if (gse is CashCounter cashCounter)
                        AddCashCounter(x, y, cashCounter);
                    else if (gse is Entry entry)
                        AddEntry(x, y, entry);
                    else if (gse is Exit exit)
                        AddExit(x, y, exit);
                    else if (gse is FuelDispenser fuelDispenser)
                        AddFuelDispenser(x, y, fuelDispenser);
                    else if (gse is FuelTank fuelTank)
                        AddFuelTank(x, y, fuelTank);
                    else if (gse is Road road)
                        AddRoad(x, y, road);
                    else if (gse is ServiceArea serviceArea)
                        AddServiceArea(x, y, serviceArea);
                    else
                        throw new InvalidCastException();
                }
        }

        private void AddBlank(int x, int y)
        {
            DataGridViewImageCell cell = (DataGridViewImageCell)grid.Rows[y].Cells[x];

            cell.Value = null;
            cell.Tag = null;
        }

        private void AddRoad(int x, int y)
        {
            DataGridViewImageCell cell = (DataGridViewImageCell)grid.Rows[y].Cells[x];

            cell.Value = ElementImages.Road;
            cell.Tag = new Road();
        }

        private void AddRoad(int x, int y, Road road)
        {
            DataGridViewImageCell cell = (DataGridViewImageCell)grid.Rows[y].Cells[x];

            cell.Value = ElementImages.Road;
            cell.Tag = road;
        }

        private void AddServiceArea(int x, int y)
        {
            DataGridViewImageCell cell = (DataGridViewImageCell)grid.Rows[y].Cells[x];

            cell.Value = ElementImages.ServiceArea;
            cell.Tag = new ServiceArea();
        }

        private void AddServiceArea(int x, int y, ServiceArea serviceArea)
        {
            DataGridViewImageCell cell = (DataGridViewImageCell)grid.Rows[y].Cells[x];

            cell.Value = ElementImages.ServiceArea;
            cell.Tag = serviceArea;
        }

        public int ColsCount
        {
            get
            {
                return grid.ColumnCount;
            }
        }

        public int RowsCount
        {
            get
            {
                return grid.RowCount;
            }
        }

        public int RoadRowIndex
        {
            get
            {
                return grid.Rows.GetLastRow(DataGridViewElementStates.Visible);
            }
        }

        private int RecalculateServiceArea()
        {
            return (int)(RowsCount * ColsCount * Topology.ServiceAreaInShares);
        }

        public Topology ToTopology()
        {

            IGasStationElement[,] gseArr = new IGasStationElement[RowsCount, ColsCount];

            DataGridViewImageCell cell;
            for (int currRow = 0; currRow < gseArr.GetLength(0); currRow++)
            {
                for (int currCol = 0; currCol < gseArr.GetLength(1); currCol++)
                {
                    cell = (DataGridViewImageCell)grid.Rows[currRow].Cells[currCol];
                    gseArr[currRow, currCol] = (IGasStationElement)cell.Tag;
                }
            }

            var topology = new Topology(gseArr, serviceAreaBorderColIndex);
            GasStation.Core.Topology.TopologyValidator.Validate(topology);
            return topology;
        }

    }
}
