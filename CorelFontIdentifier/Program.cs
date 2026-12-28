using System;
using System.Windows.Forms;

namespace DisenGraf.CorelFontIdentifier;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

