using System.Windows;

namespace SpartanSurvivors.Tool
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public const string Name = "Spartan Survivors Tool";
        public const string FileExtension = ".xml";

#if DEBUG
        public static string Version => "DEBUG";
#else
        public static string Version => $"{System.Reflection.Assembly.GetAssembly(typeof(App)).GetName().Version}";
#endif

        public App()
        {

        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
        }
    }
}
