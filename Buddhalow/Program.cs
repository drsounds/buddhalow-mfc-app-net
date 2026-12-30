namespace Buddhalow
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
#if WINDOWS
            ApplicationConfiguration.Initialize();
#endif
            new BuddhalowApp().Run();
        }
    }
}
