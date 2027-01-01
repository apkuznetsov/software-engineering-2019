using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GasStation.Bll.Services.Interfaces;
using GasStation.Core.Model;
using GasStationMs.App.Forms;
using GasStationMs.App.Properties;
using GasStation.Core.Topology;
using GasStationMs.App.Grid;

namespace GasStationMs.App.Constructor
{
    public partial class Constructor : Form
    {
        private string fullFilePath;
        private TopologyBuilder topologyBuilder;

        private readonly IFuelService fuelService;
        private DataTable fuelDataTable;

        private void Constructor_Load(object sender, EventArgs e)
        {
            LoadList();
        }

        internal void LoadList()
        {
            DataTable fuelDataTable = new DataTable();

            DataColumn column = new DataColumn();
            column.DataType = System.Type.GetType("System.Int32");
            column.ColumnName = "Id";
            column.ReadOnly = true;
            column.Unique = true;

            fuelDataTable.Columns.Add(column);

            column = new DataColumn();
            column.DataType = typeof(FuelModel);
            column.ColumnName = "Fuel";
            column.AutoIncrement = false;
            column.Caption = "Fuel";
            column.ReadOnly = false;
            column.Unique = false;
            fuelDataTable.Columns.Add(column);

            // The rows keep the shape the fuel combo box is bound to: an identifier and a fuel.
            // The identifier comes from the reference book now, so a topology saved from the
            // constructor stores the fuel it actually points at.
            foreach (var fuel in fuelService.GetAllFuels())
            {
                var row = fuelDataTable.NewRow();
                row["id"] = fuel.Id.Value;
                row["Fuel"] = new FuelModel(fuel.Id.Value, fuel.Name, fuel.Price);
                fuelDataTable.Rows.Add(row);
            }

            this.fuelDataTable = fuelDataTable;
        }

        #region drag-and-drop
        private void rbFuelDispenser_mouseDown(object sender, MouseEventArgs e)
        {
            rbFuelDispenser.Checked = true;
            canCheckRbFuelDispenser = false;
            rbFuelDispenser.DoDragDrop(rbFuelDispenser.Image, DragDropEffects.Copy);
        }

        private void rbFuelTank_mouseDown(object sender, MouseEventArgs e)
        {
            rbFuelTank.Checked = true;
            canCheckRbFuelTank = false;
            rbFuelTank.DoDragDrop(rbFuelTank.Image, DragDropEffects.Copy);
        }

        private void rbCashCounter_mouseDown(object sender, MouseEventArgs e)
        {
            rbCashCounter.Checked = true;
            canCheckRbCashCounter = false;
            rbCashCounter.DoDragDrop(rbFuelTank.Image, DragDropEffects.Copy);
        }

        private void rbEntry_mouseDown(object sender, MouseEventArgs e)
        {
            rbEntry.Checked = true;
            canCheckRbEntry = false;
            rbEntry.DoDragDrop(rbEntry.Image, DragDropEffects.Copy);
        }

        private void rbExit_mouseDown(object sender, MouseEventArgs e)
        {
            rbExit.Checked = true;
            canCheckRbExit = false;
            rbExit.DoDragDrop(rbExit.Image, DragDropEffects.Copy);
        }

        private void dgvField_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }

        private void dgvField_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                Point cursorPosition = dgvField.PointToClient(Cursor.Position);
                DataGridView.HitTestInfo hitTestInfo = dgvField.HitTest(cursorPosition.X, cursorPosition.Y);
                DataGridViewImageCell cell = (DataGridViewImageCell)dgvField[hitTestInfo.ColumnIndex, hitTestInfo.RowIndex];

                AddElement(cell);
            }
            catch (ArgumentOutOfRangeException)
            {
                return;
            }
        }
        #endregion /drag-and-drop

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Topology topology = topologyBuilder.ToTopology();
                TopologySaverAndLoader.Save(fullFilePath, topology);
                MessageBox.Show("Топология сохраненена в\n" + fullFilePath);
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
            }
        }

        private void сохранитьКакToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                DefaultExt = TopologySaverAndLoader.DotExt,
                Filter = TopologySaverAndLoader.Filter
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                fullFilePath = sfd.FileName;
                Topology topology = topologyBuilder.ToTopology();
                TopologySaverAndLoader.Save(fullFilePath, topology);
            }
        }

        private void справкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string fullFilePath = System.IO.Path.GetFullPath(Resources.ConstructorPage);
                System.Diagnostics.Process.Start(fullFilePath);
            }
            catch
            {
                MessageBox.Show("Файл справки не найден");
            }
        }

        private void оРазбработчикахToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutDevs aboutDevs = new AboutDevs();
            aboutDevs.ShowDialog();

            aboutDevs.Dispose();
            aboutDevs.Close();
        }

        private void btnOpenChooseDistributionLaw_Click(object sender, EventArgs e)
        {
            try
            {
                ChooseDistributionLaw chooseDistributionLaw = new ChooseDistributionLaw(topologyBuilder.ToTopology());
                chooseDistributionLaw.ShowDialog();
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
            }
        }
    }
}
