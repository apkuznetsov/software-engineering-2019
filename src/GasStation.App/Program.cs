using System;
using System.Windows.Forms;

namespace GasStationMs.App
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            CompositionRoot.Initialize();

            Application.Run(new CreateOrLoadTopology());
        }
    }
}
