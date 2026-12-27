using DevExpress.XtraEditors;

namespace SmartTravel.Desktop
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            WindowsFormsSettings.DefaultFont = new System.Drawing.Font("Segoe UI", 10);
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("Visual Studio 2013 Light");
            Application.Run(new GirisForm());
        }
    }
}