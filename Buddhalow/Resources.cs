namespace Buddhalow
{
    /// <summary>The files of the folder res, which are embedded in the application.</summary>
    internal static class Resources
    {
        public static Icon LoadIcon(string name)
        {
            using Stream stream = Open(name);
            return new Icon(stream);
        }

        public static Bitmap LoadBitmap(string name)
        {
            using Stream stream = Open(name);
            using Bitmap bitmap = new(stream);
            // A copy does not need the stream any more.
            return new Bitmap(bitmap);
        }

        private static Stream Open(string name) =>
            typeof(Resources).Assembly.GetManifestResourceStream(typeof(Resources), name)
            ?? throw new FileNotFoundException("The application does not contain this file.", name);
    }
}
