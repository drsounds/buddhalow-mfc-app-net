namespace Buddhalow
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            new BuddhalowApp().Run();
        }
    }
}
