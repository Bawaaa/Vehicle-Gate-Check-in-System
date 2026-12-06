using GateCheckInSystem;
using System;
using System.Windows.Forms;

namespace GateCheckInSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DatabaseHelper.InitializeDatabase();
            Application.Run(new EntryForm());
        }
    }
}