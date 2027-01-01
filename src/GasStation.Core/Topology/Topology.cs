using GasStation.Core.TemplateElements;
using System;
using GasStation.Core.Geometry;

namespace GasStation.Core.Topology
{
    [Serializable()]
    public partial class Topology
    {
        private readonly IGasStationElement[,] cells;

        public Topology(IGasStationElement[,] cells, int serviceAreaBorderColIndex)
        {
            this.cells = cells ?? throw new NullReferenceException();
            ServiceAreaBorderColIndex = serviceAreaBorderColIndex;
        }

        public IGasStationElement this[int x, int y]
        {
            get
            {
                if (x < 0)
                {
                    throw new IndexOutOfRangeException();
                }

                if (x > LastX)
                {
                    throw new IndexOutOfRangeException();
                }

                if (y < 0)
                {
                    throw new IndexOutOfRangeException();
                }

                if (y > LastY)
                {
                    throw new IndexOutOfRangeException();
                }

                return cells[y, x];
            }
        }

        public IGasStationElement this[Point2D p]
        {
            get
            {
                return this[p.X, p.Y];
            }
        }

        public int ServiceAreaBorderColIndex { get; }

        public int ColsCount
        {
            get
            {
                return cells.GetLength(1);
            }
        }

        public int RowsCount
        {
            get
            {
                return cells.GetLength(0);
            }
        }

        public int LastX
        {
            get
            {
                return ColsCount - 1;
            }
        }

        public int LastY
        {
            get
            {
                return RowsCount - 1;
            }
        }

        public Point2D FirstBorderPoint
        {
            get
            {
                return new Point2D(ServiceAreaBorderColIndex, 0);
            }
        }

        public IGasStationElement GetElement(int x, int y)
        {
            return cells[y, x];
        }

        public IGasStationElement GetElement(Point2D p)
        {
            return GetElement(p.X, p.Y);
        }

        public bool IsCashCounter(int x, int y)
        {
            return this[x, y] is CashCounter;
        }

        public bool IsCashCounter(Point2D p)
        {
            return this[p] is CashCounter;
        }

        public bool IsEntry(int x, int y)
        {
            return this[x, y] is Entry;
        }

        public bool IsEntry(Point2D p)
        {
            return this[p] is Entry;
        }

        public bool IsExit(int x, int y)
        {
            return this[x, y] is Exit;
        }

        public bool IsExit(Point2D p)
        {
            return this[p] is Exit;
        }

        public bool IsFuelDispenser(int x, int y)
        {
            return this[x, y] is FuelDispenser;
        }

        public bool IsFuelDispenser(Point2D p)
        {
            return this[p] is FuelDispenser;
        }

        public bool IsFuelTank(int x, int y)
        {
            return this[x, y] is FuelTank;
        }

        public bool IsFuelTank(Point2D p)
        {
            return this[p] is FuelTank;
        }

        public bool IsRoad(int x, int y)
        {
            return this[x, y] is Road;
        }

        public bool IsRoad(Point2D p)
        {
            return this[p] is Road;
        }

        public bool IsServiceArea(int x, int y)
        {
            return this[x, y] is ServiceArea;
        }

        public bool IsServiceArea(Point2D p)
        {
            return this[p] is ServiceArea;
        }
    }
}
