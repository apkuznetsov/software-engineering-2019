using GasStation.Core.TemplateElements;
using System;
using System.Windows.Forms;

using GasStationMs.App.Rendering;
using GasStation.Core.Topology;

namespace GasStationMs.App.Grid
{
    public partial class TopologyBuilder // Entry
    {
        private int entriesCount;

        public int EntriesCount
        {
            get
            {
                return entriesCount;
            }

            set
            {
                if (value < Topology.MinEntriesCount)
                {
                    throw new ArgumentOutOfRangeException();
                }

                if (value > Topology.MaxEntriesCount)
                {
                    throw new ArgumentOutOfRangeException();
                }

                entriesCount = value;
            }
        }

        public bool AddEntry(int x, int y)
        {
            if (CanAddEntry(x, y))
            {
                DataGridViewImageCell cell = (DataGridViewImageCell)grid.Rows[y].Cells[x];

                cell.Value = ElementImages.Entry;
                cell.Tag = new Entry();

                EntriesCount++;

                return true;
            }

            return false;
        }

        public bool AddEntry(int x, int y, Entry entry)
        {
            if (CanAddEntry(x, y))
            {
                DataGridViewImageCell cell = (DataGridViewImageCell)grid.Rows[y].Cells[x];

                cell.Value = ElementImages.Entry;
                cell.Tag = entry;

                EntriesCount++;

                return true;
            }

            return false;
        }

        private bool CanAddEntry(int x, int y)
        {
            DataGridViewImageCell cell = (DataGridViewImageCell)grid.Rows[y].Cells[x];
            bool isRoad = cell.Tag is Road;
            bool isZerothCol = x == 0;

            if (isRoad &&
                !IsRoadUnderServiceArea(x, y) &&
                !isZerothCol)
            {
                bool isNewCountOk = entriesCount + 1 <= Topology.MaxEntriesCount;

                if (isNewCountOk)
                    return true;
            }

            return false;
        }

        private bool IsRoadUnderServiceArea(int x, int y)
        {
            if (x >= serviceAreaBorderColIndex)
                return true;

            return false;
        }

        public void DeleteEntry(int x, int y)
        {
            if (entriesCount < 0)
                throw new ArgumentOutOfRangeException();

            DataGridViewImageCell cell = (DataGridViewImageCell)grid.Rows[y].Cells[x];
            bool canDelete = cell.Tag is Entry;

            if (canDelete)
            {
                cell.Tag = null;
                cell.Tag = new Road();
                cell.Value = ElementImages.Road;

                entriesCount--;
            }
            else
                throw new InvalidCastException();
        }
    }
}
