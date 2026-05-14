namespace PhoneDataWinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var appDir = AppContext.BaseDirectory;
        var datPath = Path.Combine(appDir, "phone.dat");
        if (!File.Exists(datPath))
        {
            datPath = Path.GetFullPath(Path.Combine(appDir, "..", "..", "..", "..", "phone.dat"));
        }

        var lookup = new PhoneDataLookup(datPath);
        Application.Run(new MainForm(lookup));
    }
}
